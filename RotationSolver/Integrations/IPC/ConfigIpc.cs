using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ECommons.Logging;

namespace RotationSolver.Integrations.IPC;

internal sealed class ConfigIpc : IDisposable
{
	private readonly EzIPCDisposalToken[] _tokens;

	[EzIPCEvent("Config.Changed")]
	public Action<string> ConfigChanged = null!;

	public ConfigIpc()
	{
		_tokens = EzIPC.Init(this, "RotationSolverReborn");
		ConfigStore.Changed += OnChanged;
	}

	[EzIPC("Config.Get")]
	public string? Get(string path)
		=> ConfigStore.Instance is { } store && ConfigSchema.FindPath(path) is { } setting ? ConfigValues.Format(setting.Get(store.Config)) : null;

	[EzIPC("Config.Set")]
	public bool Set(string path, string? value)
		=> value != null && ConfigStore.Instance is { } store && ConfigSchema.FindPath(path) is { } setting
		 && ConfigValues.TryParse(setting, value, out var parsed, out _) && OnFrameworkThread(() => store.Set(setting, parsed));

	[EzIPC("Config.SetTemporary")]
	public bool SetTemporary(string owner, string path, string? value)
		=> value != null && ConfigStore.Instance is { } store && ConfigSchema.FindPath(path) is { } setting
		 && ConfigValues.TryParse(setting, value, out var parsed, out _) && OnFrameworkThread(() => store.SetTemporary(owner, setting, parsed));

	[EzIPC("Config.ClearTemporary")]
	public int ClearTemporary(string owner)
		=> OnFrameworkThread(() => ConfigStore.Instance?.ClearTemporary(owner) ?? 0);

	[EzIPC("Config.Reset")]
	public bool Reset(string path)
	{
		if (ConfigStore.Instance is not { } store || ConfigSchema.FindPath(path) is not { } setting)
		{
			return false;
		}

		return OnFrameworkThread(() =>
		{
			store.Reset(setting);
			return true;
		});
	}

	public void Dispose()
	{
		ConfigStore.Changed -= OnChanged;
		foreach (var token in _tokens)
		{
			token.Dispose();
		}
	}

	private static T OnFrameworkThread<T>(Func<T> action)
		=> Svc.Framework.RunOnFrameworkThread(action).GetAwaiter().GetResult();

	private void OnChanged(string path)
	{
		try
		{
			ConfigChanged?.Invoke(path);
		}
		catch (Exception e)
		{
			PluginLog.Debug($"[Config] Config.Changed IPC subscribers failed: {e.Message}");
		}
	}
}

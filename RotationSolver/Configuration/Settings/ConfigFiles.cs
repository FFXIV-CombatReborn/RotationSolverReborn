using ECommons.Logging;

namespace RotationSolver.Configuration;

internal static class ConfigFiles
{
	private static readonly System.Text.UTF8Encoding Utf8 = new(false);

	public static string BackupPath(string path)
		=> Path.ChangeExtension(path, ".bak");

	public static string PreStandardPath(string path)
		=> Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.pre-standard.json");

	public static string StandardCopyPath(string path)
		=> Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.standard.json");

	public static string? RecoverFromDowngrade(string path, Func<string, bool> isStandard)
	{
		var copy = StandardCopyPath(path);
		if (!File.Exists(path) || !File.Exists(copy))
		{
			return null;
		}

		try
		{
			if (isStandard(File.ReadAllText(path)) || !isStandard(File.ReadAllText(copy)))
			{
				return null;
			}
		}
		catch (Exception)
		{
			return null;
		}

		var target = Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.downgrade-{DateTime.Now:yyyyMMdd-HHmmss}.json");
		try
		{
			File.Move(path, target, true);
			File.Copy(copy, path, true);
			return target;
		}
		catch (Exception e)
		{
			PluginLog.Error($"Could not restore {path} from {copy}: {e.Message}");
			return null;
		}
	}

	public static void WriteAtomic(string path, string text)
	{
		var directory = Path.GetDirectoryName(path)!;
		Directory.CreateDirectory(directory);
		var temp = Path.Combine(directory, $"{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
		try
		{
			File.WriteAllText(temp, text, Utf8);
			if (File.Exists(path))
			{
				File.Replace(temp, path, BackupPath(path), true);
			}
			else
			{
				File.Move(temp, path);
			}

			WriteStandardCopy(path, text);
		}
		finally
		{
			if (File.Exists(temp))
			{
				try
				{
					File.Delete(temp);
				}
				catch (Exception e)
				{
					PluginLog.Debug($"Could not delete {temp}: {e.Message}");
				}
			}
		}
	}

	private static void WriteStandardCopy(string path, string text)
	{
		var copy = StandardCopyPath(path);
		var temp = $"{copy}.{Guid.NewGuid():N}.tmp";
		try
		{
			File.WriteAllText(temp, text, Utf8);
			File.Move(temp, copy, true);
		}
		catch (Exception e)
		{
			PluginLog.Debug($"Could not write {copy}: {e.Message}");
			try
			{
				File.Delete(temp);
			}
			catch (Exception)
			{
			}
		}
	}

	public static string? Quarantine(string path, bool keepOriginal = false)
	{
		if (!File.Exists(path))
		{
			return null;
		}

		var target = Path.Combine(Path.GetDirectoryName(path)!,
			$"{Path.GetFileNameWithoutExtension(path)}.broken-{DateTime.Now:yyyyMMdd-HHmmss}.json");
		try
		{
			if (keepOriginal)
			{
				File.Copy(path, target, true);
			}
			else
			{
				File.Move(path, target, true);
			}

			return target;
		}
		catch (Exception e)
		{
			PluginLog.Error($"Could not keep a copy of {path} at {target}: {e.Message}");
			return null;
		}
	}

	public static void KeepPreStandardCopy(string path)
	{
		var target = PreStandardPath(path);
		if (!File.Exists(path) || File.Exists(target))
		{
			return;
		}

		try
		{
			File.Copy(path, target);
		}
		catch (Exception e)
		{
			PluginLog.Error($"Could not keep a copy of {path} at {target}: {e.Message}");
		}
	}
}

internal sealed class ConfigFileWriter(string path)
{
	private readonly Lock _lock = new();
	private string? _pending;
	private Task _task = Task.CompletedTask;
	private bool _running;

	public string Path { get; } = path;

	public void Enqueue(string text)
	{
		lock (_lock)
		{
			_pending = text;
			if (_running)
			{
				return;
			}

			_running = true;
			_task = Task.Run(WriteLoop);
		}
	}

	public void WaitIdle(TimeSpan timeout)
	{
		Task task;
		lock (_lock)
		{
			task = _task;
		}

		try
		{
			task.Wait(timeout);
		}
		catch (Exception e)
		{
			PluginLog.Error($"Waiting for {Path} to be written failed: {e.Message}");
		}
	}

	private void WriteLoop()
	{
		while (true)
		{
			string? text;
			lock (_lock)
			{
				text = _pending;
				_pending = null;
				if (text == null)
				{
					_running = false;
					return;
				}
			}

			try
			{
				ConfigFiles.WriteAtomic(Path, text);
			}
			catch (Exception e)
			{
				PluginLog.Error($"Could not write {Path}: {e}");
			}
		}
	}
}

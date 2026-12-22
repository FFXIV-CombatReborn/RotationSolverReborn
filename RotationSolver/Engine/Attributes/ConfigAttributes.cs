namespace RotationSolver.Engine.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal sealed class ConfigNodeAttribute(string key) : Attribute
{
	public string Key { get; } = key;
	public int Version { get; init; } = 1;
	public string[] Retired { get; init; } = [];
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
internal sealed class NodeAttribute(string key) : Attribute
{
	public string Key { get; } = key;
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
internal sealed class FormerKeysAttribute(params string[] keys) : Attribute
{
	public string[] Keys { get; } = keys;
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
internal sealed class AllowTransparencyAttribute : Attribute;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
internal sealed class NotSettingAttribute : Attribute;

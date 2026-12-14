namespace RotationSolver.Engine.Attributes;

[AttributeUsage(AttributeTargets.Enum)]
internal sealed class LocalizedNamesAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Field)]
internal sealed class NotLocalizedAttribute : Attribute
{
}

namespace RotationSolver.Configuration;

internal sealed class ConfigOverrideSlot<T>
{
	public bool Active;
	public T Value = default!;
}

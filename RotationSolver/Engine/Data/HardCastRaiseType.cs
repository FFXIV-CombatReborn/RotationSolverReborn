namespace RotationSolver.Engine.Data;

/// <summary>
/// Hostile target.
/// </summary>
public enum HardCastRaiseType : byte
{
	/// <summary>
	///
	/// </summary>
	[Description("Don't hard-cast Raise")]
	NoHardCast,

	/// <summary>
	///
	/// </summary>
	[Description("Raise while Swiftcast is on cooldown")]
	HardCastNormal,

	/// <summary>
	///
	/// </summary>
	[Description("Raise while Swiftcast is on cooldown and the other healers are dead")]
	HardCastOnlyHealer,

	/// <summary>
	///
	/// </summary>
	[Description("Raise while Swiftcast's cooldown is longer than the Raise cast time")]
	HardCastSwiftCooldown,

	/// <summary>
	/// 
	/// </summary>
	[Description("Raise while Swiftcast's cooldown is longer than the Raise cast time and the other healers are dead")]
	HardCastOnlyHealerSwiftCooldown,
}
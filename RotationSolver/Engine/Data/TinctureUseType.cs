namespace RotationSolver.Engine.Data;

/// <summary>
/// Where to use tinctures.
/// </summary>
public enum TinctureUseType : byte
{
	/// <summary>
	/// Do not use tinctures.
	/// </summary>
	[Description("Don't use")]
	Nowhere,

	/// <summary>
	/// Only use tinctures in high-end duties.
	/// </summary>
	[Description("Use in high-end duties")]
	InHighEndDuty,

	/// <summary>
	/// Use tinctures anywhere.
	/// </summary>
	[Description("Use anywhere")]
	Anywhere,
}
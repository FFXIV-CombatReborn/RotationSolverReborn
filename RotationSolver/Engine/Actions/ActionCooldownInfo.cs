using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Engine.Actions;

/// <summary>
/// The action cooldown information.
/// </summary>
public readonly struct ActionCooldownInfo : ICooldown
{
	private readonly IBaseAction _action;

	/// <summary>
	/// The cooldown group.
	/// </summary>
	public byte CoolDownGroup { get; }

	/// <summary>
	/// Gets the cooldown detail.
	/// </summary>
	private unsafe RecastDetail* CoolDownDetail => ActionIdHelper.GetCoolDownDetail(CoolDownGroup);

	/// <summary>
	/// Gets the total recast time.
	/// </summary>
	public unsafe float RecastTime => CoolDownDetail == null ? 0 : CoolDownDetail->Total;

	/// <summary>
	/// Gets the elapsed recast time minus the default GCD remain.
	/// </summary>
	public float RecastTimeElapsed => RecastTimeElapsedRaw - DataCenter.DefaultGCDRemain;

	/// <summary>
	/// Gets the raw elapsed recast time.
	/// </summary>
	internal unsafe float RecastTimeElapsedRaw => CoolDownDetail == null ? 0 : CoolDownDetail->Elapsed;
	float ICooldown.RecastTimeElapsedRaw => RecastTimeElapsedRaw;

	/// <summary>
	/// Gets a value indicating whether the action is cooling down.
	/// </summary>
	public unsafe bool IsCoolingDown => ActionIdHelper.IsCoolingDown((ActionID)_action.Info.AdjustedID);

	/// <summary>
	/// Gets the remaining recast time.
	/// </summary>
	public float RecastTimeRemain => RecastTime - RecastTimeElapsedRaw;

	/// <summary>
	/// Gets a value indicating whether the action has at least one charge.
	/// </summary>
	public bool HasOneCharge => !IsCoolingDown || RecastTimeElapsedRaw >= RecastTimeOneChargeRaw;

	/// <summary>
	/// Gets the current number of charges.
	/// </summary>
	public unsafe ushort CurrentCharges
	{
		get
		{
			var actionManager = ActionManager.Instance();
			if (actionManager == null)
			{
				return 0;
			}

			var fullCharges = FullCharges;
			if (fullCharges > 1 && MaxCharges == 1)
			{
				var detail = CoolDownDetail;
				return detail != null && detail->IsActive && detail->Elapsed < detail->Total / fullCharges ? (ushort)0 : (ushort)1;
			}

			return (ushort)actionManager->GetCurrentCharges(_action.Info.AdjustedID);
		}
	}

	/// <summary>
	/// Gets the maximum number of charges.
	/// </summary>
	public ushort MaxCharges => Math.Max(ActionManager.GetMaxCharges(_action.Info.AdjustedID, (uint)DataCenter.PlayerSyncedLevel()), (ushort)1);

	private ushort FullCharges => Math.Max(ActionManager.GetMaxCharges(_action.Info.AdjustedID, 100), (ushort)1);

	/// <summary>
	/// Gets the raw recast time for one charge.
	/// </summary>
	public float RecastTimeOneChargeRaw => ActionManager.GetAdjustedRecastTime(ActionType.Action, _action.Info.AdjustedID) / 1000f;
	float ICooldown.RecastTimeOneChargeRaw => RecastTimeOneChargeRaw;

	/// <summary>
	/// Gets the remaining recast time for one charge minus the default GCD remain.
	/// </summary>
	public float RecastTimeRemainOneCharge => RecastTimeRemainOneChargeRaw - DataCenter.DefaultGCDRemain;

	/// <summary>
	/// Gets the raw remaining recast time for one charge.
	/// </summary>
	internal float RecastTimeRemainOneChargeRaw
	{
		get
		{
			var oneCharge = RecastTimeOneChargeRaw;
			if (oneCharge <= 0f || CurrentCharges >= MaxCharges)
			{
				return 0f;
			}

			var remain = RecastTimeRemain;
			if (remain <= 0f)
			{
				return 0f;
			}

			var mod = remain % oneCharge;
			return mod == 0f ? oneCharge : mod;
		}
	}

	/// <summary>
	/// Gets the elapsed recast time for one charge minus the default GCD elapsed.
	/// </summary>
	public float RecastTimeElapsedOneCharge => RecastTimeElapsedOneChargeRaw - DataCenter.DefaultGCDElapsed;

	/// <summary>
	/// Gets the raw elapsed recast time for one charge.
	/// </summary>
	private float RecastTimeElapsedOneChargeRaw
	{
		get
		{
			var oneCharge = RecastTimeOneChargeRaw;
			return oneCharge <= 0f ? 0f : RecastTimeElapsedRaw % oneCharge;
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ActionCooldownInfo"/> struct.
	/// </summary>
	/// <param name="action">The action.</param>
	public ActionCooldownInfo(IBaseAction action)
	{
		_action = action;
		CoolDownGroup = _action.Action.GetCoolDownGroup();
	}

	/// <summary>
	/// Determines whether one charge has elapsed after the specified GCD count and offset.
	/// </summary>
	/// <param name="gcdCount">The GCD count.</param>
	/// <param name="offset">The offset.</param>
	/// <returns>True if one charge has elapsed; otherwise, false.</returns>
	public bool ElapsedOneChargeAfterGCD(uint gcdCount = 0, float offset = 0)
	{
		return ElapsedOneChargeAfter(DataCenter.GCDTime(gcdCount, offset));
	}

	/// <summary>
	/// Determines whether one charge has elapsed after the specified time.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <returns>True if one charge has elapsed; otherwise, false.</returns>
	public bool ElapsedOneChargeAfter(float time)
	{
		return IsCoolingDown && time <= RecastTimeElapsedOneCharge;
	}

	/// <summary>
	/// Determines whether the action has elapsed after the specified GCD count and offset.
	/// </summary>
	/// <param name="gcdCount">The GCD count.</param>
	/// <param name="offset">The offset.</param>
	/// <returns>True if the action has elapsed; otherwise, false.</returns>
	public bool ElapsedAfterGCD(uint gcdCount = 0, float offset = 0)
	{
		return ElapsedAfter(DataCenter.GCDTime(gcdCount, offset));
	}

	/// <summary>
	/// Determines whether the action has elapsed after the specified time.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <returns>True if the action has elapsed; otherwise, false.</returns>
	public bool ElapsedAfter(float time)
	{
		return IsCoolingDown && time <= RecastTimeElapsed;
	}

	/// <summary>
	/// Determines whether the action will have one charge after the specified GCD count and offset.
	/// </summary>
	/// <param name="gcdCount">The GCD count.</param>
	/// <param name="offset">The offset.</param>
	/// <returns>True if the action will have one charge; otherwise, false.</returns>
	public bool WillHaveOneChargeGCD(uint gcdCount = 0, float offset = 0)
	{
		return WillHaveOneCharge(DataCenter.GCDTime(gcdCount, offset));
	}

	/// <summary>
	/// Determines whether the action will have one charge after the specified remaining time.
	/// </summary>
	/// <param name="remain">The remaining time.</param>
	/// <returns>True if the action will have one charge; otherwise, false.</returns>
	public bool WillHaveOneCharge(float remain)
	{
		return HasOneCharge || RecastTimeRemainOneCharge <= remain;
	}

	/// <summary>
	/// Determines whether the action will have the specified number of charges after the given GCD count and offset.
	/// </summary>
	/// <param name="charges">The number of charges.</param>
	/// <param name="gcdCount">The GCD count.</param>
	/// <param name="offset">The offset.</param>
	/// <returns>True if the action will have the specified number of charges; otherwise, false.</returns>
	public bool WillHaveXChargesGCD(uint charges, uint gcdCount = 0, float offset = 0)
	{
		return WillHaveXCharges(charges, DataCenter.GCDTime(gcdCount, offset));
	}

	/// <summary>
	/// Determines whether the action will have the specified number of charges after the given remaining time.
	/// </summary>
	/// <param name="charges">The number of charges.</param>
	/// <param name="remain">The remaining time.</param>
	/// <returns>True if the action will have the specified number of charges; otherwise, false.</returns>
	public bool WillHaveXCharges(uint charges, float remain)
	{
		if (charges > MaxCharges)
		{
			return false;
		}

		if (charges <= CurrentCharges)
		{
			return true;
		}

		var requiredTime = (charges - CurrentCharges - 1) * RecastTimeOneChargeRaw;
		return RecastTimeRemainOneCharge <= remain - requiredTime;
	}

	/// <summary>
	/// Determines whether the action was just used after the specified time.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <returns>True if the action was just used; otherwise, false.</returns>
	public bool JustUsedAfter(float time)
	{
		if (!ActionIdHelper.IsCoolingDownGroup(CoolDownGroup))
		{
			return false;
		}

		var oneCharge = RecastTimeOneChargeRaw;
		var elapsed = oneCharge <= 0f ? 0f : RecastTimeElapsedRaw % oneCharge;
		return elapsed + DataCenter.DefaultGCDRemain < time;
	}

	/// <summary>
	/// Checks the cooldown status of the action.
	/// </summary>
	/// <param name="isEmpty">Indicates whether the action is empty.</param>
	/// <param name="gcdCountForAbility">The GCD count for the ability.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	internal bool CooldownCheck(bool isEmpty, byte gcdCountForAbility)
	{
		if (!_action.Info.IsGeneralGCD)
		{
			if (IsCoolingDown)
			{
				if (_action.Info.IsRealGCD)
				{
					if (!WillHaveOneChargeGCD(0, 0))
					{
						return false;
					}
				}
				else
				{
					if (!HasOneCharge && RecastTimeRemainOneChargeRaw > DataCenter.DefaultGCDRemain)
					{
						return false;
					}
				}
			}

			if (!isEmpty)
			{
				var unavailable = (FullCharges - MaxCharges) * RecastTimeOneChargeRaw;
				if (RecastTimeRemain - unavailable > DataCenter.DefaultGCDRemain + (DataCenter.DefaultGCDTotal * gcdCountForAbility))
				{
					return false;
				}
			}
		}

		if (!_action.Info.IsRealGCD)
		{
			if (Player.AnimationLock > 0f || !HasOneCharge)
			{
				return false;
			}
		}
		return true;
	}
}

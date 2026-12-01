namespace FrogBattleV4.Core.Abilities;

/// <summary>
/// Small scope object for a single ability's resolution.
/// </summary>
/// <param name="User">User of the ability.</param>
/// <param name="Targeting">Target of the ability.</param>
public record ResolutionScope(EntityUid User, TargetingContext Targeting);
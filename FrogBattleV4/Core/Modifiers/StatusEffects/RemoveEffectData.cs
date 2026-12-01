namespace FrogBattleV4.Core.Modifiers.StatusEffects;

/// <summary>
/// Determines what effects will be removed and in what way.
/// </summary>
/// <param name="Predicate">The predicate to be checked against effects.</param>
/// <param name="AmountToRemove">How many effects that match the predicate should be removed.</param>
/// <param name="RemovedStacks">How many stacks of the effect should be removed (for a stack-remove effect).</param>
public record RemoveEffectData(
    StatusEffectPredicate Predicate,
    int AmountToRemove = 1,
    int RemovedStacks = 1);
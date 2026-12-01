namespace FrogBattleV4.Core.Modifiers.StatusEffects;

/// <summary>
/// Defines a predicate to be matched against status effect instances.
/// </summary>
/// <param name="AllowedTypes">Types of effects allowed. </param>
/// <param name="Turns">Number predicate for the status effect's current turns.</param>
/// <param name="Stacks">Number predicate for the status effect's current stacks.</param>
public record StatusEffectPredicate(
    StatusEffectTypes AllowedTypes,
    NumberPredicate? Turns = null,
    NumberPredicate? Stacks = null) : IGamePredicate<StatusEffectInstance>, IGamePredicate<EffectAppliedEventArgs>
{
    /// <summary>
    /// Specifies a predicate that selects any buffs.
    /// </summary>
    public static readonly StatusEffectPredicate Buffs = new(StatusEffectTypes.Buffs);

    /// <summary>
    /// Specifies a predicate that selects any debuffs.
    /// </summary>
    public static readonly StatusEffectPredicate Debuffs = new(StatusEffectTypes.Debuffs);

    public bool Evaluate(StatusEffectInstance value)
    {
        return AllowedTypes.HasFlag(ToFlagEnum(value.Definition.Type)) &&
               (Turns.SafeEvaluate(value.Turns)) &&
               (Stacks.SafeEvaluate(value.Stacks));
    }

    public bool Evaluate(EffectAppliedEventArgs value)
    {
        return AllowedTypes.HasFlag(ToFlagEnum(value.EffectType)) &&
               (Turns.SafeEvaluate(value.Turns)) &&
               (Stacks.SafeEvaluate(value.Stacks));
    }

    private static StatusEffectTypes ToFlagEnum(StatusEffectType value) => (StatusEffectTypes)(1 << (int)value);
}

[System.Flags] public enum StatusEffectTypes
{
    None,
    Unspecified = 1 << StatusEffectType.None,
    Buffs = 1 << StatusEffectType.Buff,
    Debuffs = 1 << StatusEffectType.Debuff,
}
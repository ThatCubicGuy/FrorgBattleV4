using System;
using System.Diagnostics.Contracts;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat;

namespace FrogBattleV4.Core.Modifiers.StatusEffects;

public class StatusEffectInstance(StatusEffect definition) : IModifierProvider
{
    private bool _justAdded = true;
    public required StatusEffectId Id { get; init; }
    public required EntityUid Applicant { get; init; }
    public required EntityUid Holder { get; init; }
    public StatusEffectType Type { get; } = definition.Type;
    public StatusEffectFlags Flags { get; } = definition.Properties;
    public StatusEffect Definition { get; } = definition;

    public bool IsBuff => Type is StatusEffectType.Buff;
    public bool IsDebuff => Type is StatusEffectType.Debuff;

    public int Turns
    {
        get;
        set => field = Definition.MaxDuration.HasValue
            ? Math.Clamp(value, 0, Definition.MaxDuration.Value)
            : Math.Max(value, 0);
    }

    public int Stacks
    {
        get;
        set => field = Math.Clamp(value, 0, Definition.MaxStacks);
    }

    [Pure]
    public bool ShouldRemove() => Stacks <= 0 || (Turns <= 0 && !HasProperty(StatusEffectFlags.Infinite));

    public void OnTick(TurnMoment moment, BattleEnvironment env, CommandBuilder builder)
    {
        foreach (var mutator in Definition.Mutators)
        {
            mutator.Tick(moment, this, env, builder);
        }

        if (_justAdded)
        {
            _justAdded = false;
            return;
        }

        if (moment == (HasProperty(StatusEffectFlags.StartTick) ? TurnMoment.Start : TurnMoment.End))
        {
            Turns -= 1;
        }
    }

    [Pure]
    public ModifierStack GetContributingModifiers(IQuery query, BattleEnvironment env, in ModifierContext ctx)
    {
        return Definition.Modifiers.GetContributingModifiers(query, env, ctx) * Stacks;
    }

    [Pure]
    public bool HasProperty(StatusEffectFlags flag)
    {
        return Flags.HasFlag(flag);
    }

    public override string ToString() => $"[{Id.Value.Path} x{Stacks} ({Turns})]";
}
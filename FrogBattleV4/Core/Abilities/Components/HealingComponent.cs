using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat.Commands;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Abilities.Components;

public class HealingComponent : CommandComponent
{
    public required AmountFormula Formula { get; init; }
    public required HealFlags Flags { get; init; }
    public HealingProperties Properties { get; init; }

    public override void GenerateCommands(ResolutionScope scope, BattleEnvironment env, CommandBuilder builder)
    {
        builder.Emit(new HealCommand
        {
            Amount = Formula.Resolve(scope, env),
            Flags = Flags,
            Relation = new RelationContext
            {
                Actor = scope.User,
                Target = scope.Targeting.Target,
            },
        });

        if (Properties.CleansedDebuffs == 0) return;

        builder.Emit(new RemoveEffectCommand
        {
            Data = new RemoveEffectData(StatusEffectPredicate.Debuffs, Properties.CleansedDebuffs),
            Relation = new RelationContext
            {
                Actor = scope.User,
                Target = scope.Targeting.Target,
            },
        });
    }
}

/// <summary>
/// Defines extra properties for the healing.
/// </summary>
/// <param name="CleansedDebuffs">How many debuffs this healing can cleanse, if any.</param>
public readonly record struct HealingProperties(int CleansedDebuffs = 0);
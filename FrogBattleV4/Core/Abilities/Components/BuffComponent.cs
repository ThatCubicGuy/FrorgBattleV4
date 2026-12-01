using FrogBattleV4.Core.Combat.Commands;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core.Abilities.Components;

// Buff and debuff components are regarded separately due to generally wanting to accept buffs,
// while debuffs should try to be resisted.
public class BuffComponent : CommandComponent
{
    public required ApplyEffectData Data { get; init; }

    public override void GenerateCommands(ResolutionScope scope, BattleEnvironment env, CommandBuilder builder)
    {
        builder.Emit(new ApplyEffectCommand
        {
            ApplicationChance = 1,
            Data = Data,
            Relation = new RelationContext
            {
                Actor = scope.User,
                Target = scope.Targeting.Target,
            },
        });
    }
}
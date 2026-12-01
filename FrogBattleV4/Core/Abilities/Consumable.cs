using System;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace FrogBattleV4.Core.Abilities;

/// <summary>
/// Consumables support your team in various ways.
/// </summary>
public class Consumable
{
    /// <summary>
    /// The total amount of this consumable that a character will hold.
    /// </summary>
    public required int MaxUses { get; init; }

    /// <summary>
    /// A cooldown between every use of the consumable.
    /// </summary>
    public int Cooldown { get; init; }

    public required ImmutableArray<CommandComponent> Components { get; init; }

    public ConsumableTarget Targeting { get; init; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <param name="mainTarget"></param>
    /// <param name="env"></param>
    /// <param name="builder"></param>
    public void Resolve(EntityUid user, EntityUid mainTarget, BattleEnvironment env, CommandBuilder builder)
    {
        var targets = Targeting switch
        {
            ConsumableTarget.This => [user],
            ConsumableTarget.Ally => [mainTarget],
            ConsumableTarget.Team => env.GetNeighbors(user).ToArray(),
            _ => throw new InvalidEnumArgumentException(nameof(Targeting), (int)Targeting, typeof(ConsumableTarget)),
        };

        foreach (var commandComponent in Components)
        {
            foreach (var target in targets)
            {
                commandComponent.GenerateCommands(new ResolutionScope(user, new TargetingContext
                {
                    Target = target,
                    Rank = 0,
                }), env, builder);
            }
        }
    }
}

[JsonConverter(typeof(JsonStringEnumConverter<ConsumableTarget>))]
public enum ConsumableTarget
{
    [JsonStringEnumMemberName("this")]
    This,
    [JsonStringEnumMemberName("ally")]
    Ally,
    [JsonStringEnumMemberName("team")]
    Team,
}
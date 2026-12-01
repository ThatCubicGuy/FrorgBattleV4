using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat.Commands;

namespace FrogBattleV4.Core.Abilities.Requirements;

// TODO (Nova): massive rework lmao i'm so bad at this
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Costs.SingleCost), "single")]
[JsonDerivedType(typeof(Costs.ConditionalCost), "conditional")]
public abstract class CostComponent : IShardRequirement
{
    public CostType Type { get; init; } = CostType.None;
    public abstract IEnumerable<MutateCommand> GetCost(LinkResolutionState state, BattleEnvironment env);

    public void GenerateFulfill(LinkResolutionState state, BattleEnvironment env, CommandBuilder builder)
    {
        if (Type == CostType.Check) return;
        foreach (var cost in GetCost(state, env))
        {
            builder.Emit(cost);
        }
    }

    public bool IsFulfilled(LinkResolutionState state, BattleEnvironment env)
    {
        return Type == CostType.Soft || GetCost(state, env).All(cost =>
            cost.TotalAmount <= env.GetPoolValue(cost.Relation.Target, cost.TargetPool));
    }
}

public enum CostType
{
    None,
    /// <summary>
    /// Does not require the resource to be above the threshold, consumes it anyway.
    /// </summary>
    Soft,
    /// <summary>
    /// Only requires the used resource to pass the threshold, does not consume it.
    /// </summary>
    Check,
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Flat), "flat")]
[JsonDerivedType(typeof(Percentage), "percentage")]
[JsonDerivedType(typeof(StatPercentage), "stat_percentage")]
public abstract record CostFormula
{
    private CostFormula()
    {
    }

    public abstract double Resolve(EntityUid user, BattleEnvironment env);

    public sealed record Flat(double Amount) : CostFormula
    {
        public override double Resolve(EntityUid user, BattleEnvironment env)
        {
            return Amount;
        }
    }

    public sealed record StatPercentage(StatName Scalar, double Ratio) : CostFormula
    {
        public override double Resolve(EntityUid user, BattleEnvironment env)
        {
            return new StatQuery
            {
                Stat = Scalar,
                Subject = user,
            }.Calculate(env) * Ratio;
        }
    }

    public sealed record Percentage(PoolName Pool, double Ratio) : CostFormula
    {
        public override double Resolve(EntityUid user, BattleEnvironment env)
        {
            return new PoolStatQuery
            {
                Pool = Pool,
                Channel = PoolStatChannel.Max,
                Subject = user,
            }.Calculate(env) * Ratio;
        }
    }
}
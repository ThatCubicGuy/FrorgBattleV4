using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Decisions;

namespace FrogBattleV4.Core.Combat;

// Note: Could probably be an abstract class.
public interface IAction
{
    /// <summary>
    /// Gets the entity taking action in this <see cref="IAction"/>.
    /// </summary>
    EntityUid Actor { get; }

    /// <summary>
    /// Indicates whether this action should be rescheduled after it ends.
    /// The action value it will be enqueued with is 10,000 / SPD of Actor.
    /// </summary>
    bool Periodic { get; }

    /// <summary>
    /// Indicates whether status effects, mutators, and others should tick during this action.
    /// </summary>
    bool TicksEffects { get; }

    // ^ Pretty silly implementation for these...
    Task<TurnDecision> GetDecisionAsync(BattleEnvironment env, CancellationToken token);
}

/// <summary>
/// An instant action does not have an action value, has a predetermined decision, and is
/// executed before any other turn (scheduled action) and after instant actions enqueued before it.
/// </summary>
/// <param name="Actor">Entity UID of the actor in this action.</param>
/// <param name="Decision">Predefined decision that will be executed when the action happens.</param>
public record InstantAction(EntityUid Actor, TurnDecision Decision) : IAction
{
    public Task<TurnDecision> GetDecisionAsync(BattleEnvironment env, CancellationToken token)
    {
        return Task.FromResult(Decision);
    }

    bool IAction.Periodic => false;
    bool IAction.TicksEffects => false;
}

/// <summary>
/// A turn is an action scheduled in the battle manager's turn queue with a base action value.
/// </summary>
/// <param name="Actor">The actor that will take action during this turn.</param>
/// <param name="BaseActionValue">The base action value of this turn.</param>
public record ScheduledTurn(EntityUid Actor, double BaseActionValue, IDecisionProvider DecisionProvider) : IAction
{
    public Task<TurnDecision> GetDecisionAsync(BattleEnvironment env, CancellationToken token)
    {
        return DecisionProvider.GetSelectionAsync(new PlayerDecisionRequest(Actor, env), token);
    }

    bool IAction.Periodic => true;
    bool IAction.TicksEffects => true;
}
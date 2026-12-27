using System;
using System.Linq;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Modifiers.StatusEffects;

namespace FrogBattleV4.Core;

// Note: There are some inconsistencies in event naming relating to who is the subject

public sealed partial class BattleManager
{
    /// <summary>
    /// Raised when the battle starts.
    /// </summary>
    public event EventHandler<BattleStartedEventArgs>? BattleStarted;

    /// <summary>
    /// Raised when the battle ends, providing information about the winning team.
    /// </summary>
    public event EventHandler<BattleEndedEventArgs>? BattleEnded;

    /// <summary>
    /// Raised when a turn begins.
    /// </summary>
    public event EventHandler<TurnEventArgs>? TurnStarted;

    /// <summary>
    /// Raised when an entity takes damage.
    /// </summary>
    /// <remarks>Sender deals damage to Target.</remarks>
    public event EventHandler<DamageTakenEventArgs>? DamageTaken; // by: Target

    /// <summary>
    /// Raised when an entity receives healing.
    /// </summary>
    /// <remarks>Sender heals Target.</remarks>
    public event EventHandler<HealingReceivedEventArgs>? HealingReceived; // by: Target

    /// <summary>
    /// Raised when an entity's HP is reduced to 0.
    /// </summary>
    /// <remarks>Sender downs Target.</remarks>
    public event EventHandler<EntityDownedEventArgs>? EntityDowned; // by: Sender

    /// <summary>
    /// Raised when an entity's HP is restored from 0.
    /// </summary>
    /// <remarks>Sender revives Target.</remarks>
    public event EventHandler<EntityRevivedEventArgs>? EntityRevived; // by: Sender

    // the sender mutated the pool of the target
    /// <summary>
    /// Raised when a resource owned by an entity is modified in any way.
    /// </summary>
    /// <remarks>Sender mutates a pool of Target.</remarks>
    public event EventHandler<PoolMutatedEventArgs>? PoolMutated; // by: Sender

    /// <summary>
    /// Raised when an entity has an effect applied to themself.
    /// </summary>
    /// <remarks>Sender applies an effect to Target.</remarks>
    public event EventHandler<EffectAppliedEventArgs>? EffectApplied; // by: Sender

    /// <summary>
    /// Raised when an entity has an effect removed from themself.
    /// </summary>
    /// <remarks>Sender removes an effect from Target.</remarks>
    public event EventHandler<EffectRemovedEventArgs>? EffectRemoved; // by: Sender

    /// <summary>
    /// Raised when an entity resists an effect being applied to themself.
    /// </summary>
    /// <remarks>Sender tries to apply an effect to Target.</remarks>
    public event EventHandler<EffectResistedEventArgs>? EffectResisted; // by: Target

    /// <summary>
    /// Raised when an entity has their turn advanced in the action order.
    /// </summary>
    /// <remarks>Sender advances the turn of Target.</remarks>
    public event EventHandler<TurnAdvancedEventArgs>? TurnAdvanced; // by: Sender

    /// <summary>
    /// Raised when an entity has a turn enqueued in the action order.
    /// </summary>
    /// <remarks>Sender enqueues a turn for Target. Usually the same entity.</remarks>
    public event EventHandler<ActionEnqueuedEventArgs>? ActionEnqueued; // by: Sender

    private void OnBattleStarted(BattleStartedEventArgs e)
    {
        BattleStarted?.Invoke(this, e);
    }

    private void OnBattleEnded(BattleEndedEventArgs e)
    {
        BattleEnded?.Invoke(this, e);
    }

    private void OnTurnStarted(TurnEventArgs e)
    {
        TurnStarted?.Invoke(this, e);
    }

    private void OnDamageTaken(DamageTakenEventArgs e)
    {
        DamageTaken?.Invoke(this, e);
    }

    private void OnHealingReceived(HealingReceivedEventArgs e)
    {
        HealingReceived?.Invoke(this, e);
    }

    private void OnEntityDowned(EntityDownedEventArgs e)
    {
        // Remove the actions of whatever entity was downed
        _scheduler.RemoveActionsOf(e.Target);

        // Check if the team still has members
        if (Teams[Entities[e.Target].Team].GetOnFieldMembers().All(entity => Entities[entity].Downed))
        {
            // For now there's only 2 teams so we interrupt once one loses all members
            _scheduler.Interrupt();
        }

        EntityDowned?.Invoke(this, e);
    }

    private void OnEntityRevived(EntityRevivedEventArgs e)
    {
        // Reschedule the revived entity's actions
        _scheduler.Schedule(GetScheduledAction(e.Target));
        EntityRevived?.Invoke(this, e);
    }

    private void OnPoolMutated(PoolMutatedEventArgs e)
    {
        PoolMutated?.Invoke(this, e);
    }

    private void OnEffectApplied(EffectAppliedEventArgs e)
    {
        EffectApplied?.Invoke(this, e);
    }

    private void OnEffectRemoved(EffectRemovedEventArgs e)
    {
        EffectRemoved?.Invoke(this, e);
    }

    private void OnEffectResisted(EffectResistedEventArgs e)
    {
        EffectResisted?.Invoke(this, e);
    }

    private void OnTurnAdvanced(TurnAdvancedEventArgs e)
    {
        TurnAdvanced?.Invoke(this, e);
    }

    private void OnActionEnqueued(ActionEnqueuedEventArgs e)
    {
        ActionEnqueued?.Invoke(this, e);
    }
}

public class BattleStartedEventArgs : EventArgs
{
    // Nothing for now?
}

public class BattleEndedEventArgs : EventArgs
{
    public required TeamUid Winner { get; init; }
}

public class TurnEventArgs : EventArgs
{
    public required EntityUid Actor { get; init; }
}

public class DamageTakenEventArgs : BattleCommandEventArgs, IDeltaEventArgs
{
    public required double Amount { get; init; }
    public required DamageMetadata Metadata { get; init; }
    public required bool IsCrit { get; init; }
    double IDeltaEventArgs.Delta => Amount;
}

public class HealingReceivedEventArgs : BattleCommandEventArgs, IDeltaEventArgs
{
    public required double Amount { get; init; }
    public required HealFlags Flags { get; init; }
    double IDeltaEventArgs.Delta => Amount;
}

public class EntityDownedEventArgs : BattleCommandEventArgs;

public class EntityRevivedEventArgs : BattleCommandEventArgs;

public class PoolMutatedEventArgs : BattleCommandEventArgs, IDeltaEventArgs
{
    public required PoolName Pool { get; init; }
    public required double OldValue { get; init; }
    public required double NewValue { get; init; }
    public double Delta => NewValue - OldValue;
}

public class EffectAppliedEventArgs : BattleCommandEventArgs
{
    public required StatusEffectId EffectId { get; init; }
    public required StatusEffectType EffectType { get; init; }
    public required int Turns { get; init; }
    public required int Stacks { get; init; }
}

public class EffectRemovedEventArgs : BattleCommandEventArgs
{
    public required StatusEffectId EffectId { get; init; }
    public required int TurnsLeft { get; init; }
    public required int Stacks { get; init; }
}

public class EffectResistedEventArgs : BattleCommandEventArgs
{
    public required StatusEffectId EffectId { get; init; }
}

public class TurnAdvancedEventArgs : BattleCommandEventArgs
{
    public required double AdvanceAmount { get; init; }
}

public class ActionEnqueuedEventArgs : BattleCommandEventArgs;
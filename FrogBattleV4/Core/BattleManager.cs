using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Registries;

namespace FrogBattleV4.Core;

public sealed partial class BattleManager
{
    private readonly SeededBattleRng _rng;
    private readonly CommandResolver _commandResolver;
    private readonly RegistryManager _registryManager;
    private CommandBuilder _commandBuilder;

    private BattleManager(ImmutableDictionary<EntityUid, EntityInstance> entities,
        ImmutableDictionary<TeamUid, TeamInstance> teams,
        RegistryManager registryManager)
    {
        CreationTime = DateTime.UtcNow.Ticks;
        _rng = new SeededBattleRng(CreationTime.GetHashCode());
        _commandResolver = new CommandResolver(this);
        _commandBuilder = new CommandBuilder();

        Entities = entities;
        Teams = teams;
        _registryManager = registryManager;
    }

    public ImmutableDictionary<EntityUid, EntityInstance> Entities { get; private set; }
    public ImmutableDictionary<TeamUid, TeamInstance> Teams { get; private set; }

    public long CreationTime { get; }
    private TurnScheduler Scheduler { get; } = new();

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // TODO (Nova): incomplete
        foreach (var turn in GetScheduledActions(Entities.Keys))
        {
            Scheduler.Schedule(turn);
        }

        OnBattleStarted();
        IAction? previous = null;
        while (!cancellationToken.IsCancellationRequested && Scheduler.MoveNext())
        {
            var env = GetEnvironment();
            var action = Scheduler.Current;
            _commandBuilder = new CommandBuilder();

            // TODO (Nova): Status effect ticks should only happen on *scheduled* turns, not instant actions
            if (previous is not null) Entities[previous.Actor].Tick(TurnMoment.End, env, _commandBuilder);
            previous = action;
            // Tick current entity's start mutators
            Entities[action.Actor].Tick(TurnMoment.Start, env, _commandBuilder);

            // Mutator commands are executed separately
            _commandBuilder.Flush(_commandResolver);

            // Also check whether this entity was downed by DoT
            if (Entities[action.Actor].Downed) continue;

            OnTurnStarted(new TurnEventArgs
            {
                Actor = action.Actor,
            });

            // Player decision happens here
            var decision = await action.GetDecisionAsync(env, cancellationToken);

            switch (decision)
            {
                case ShardLinkDecision shardLinkDecision:
                    ExecuteShardLink(shardLinkDecision, action, env);
                    break;
                case ConsumableDecision consumableDecision:
                    ExecuteConsumable(consumableDecision, action, env);
                    break;
                default:
                    Logger.WriteLog("Unhandled decision type: " + decision.GetType().Name);
                    break;
            }

            // Flush added commands
            _commandBuilder.Flush(_commandResolver);
            // Flush potential reaction commands from resolution
            _commandBuilder.FlushClean(_commandResolver);

            // Reschedule actions
            Scheduler.Schedule(new ScheduledTurn(action.Actor, 10000 / new StatQuery
            {
                Subject = action.Actor,
                Stat = StatName.Spd,
            }.Calculate(env), Teams[Entities[action.Actor].Team].Provider));
        }

        if (cancellationToken.IsCancellationRequested)
        {
            // Maybe some other potential logic for cancellation
            return;
        }

        OnBattleEnded();
    }

    /// <summary>
    /// Returns a new battle environment populated with the current entities and teams, and no subjective modifiers.
    /// </summary>
    /// <returns>A new <see cref="BattleEnvironment"/> instance.</returns>
    public BattleEnvironment GetEnvironment()
    {
        return new BattleEnvironment(Entities, Teams, _registryManager.Fighters, _registryManager.Shards, [/*TODO*/]);
    }

    private ScheduledTurn GetScheduledAction(EntityUid entity)
    {
        return new ScheduledTurn(entity, 10000 / new StatQuery
        {
            Subject = entity,
            Stat = StatName.Spd,
        }.Calculate(GetEnvironment()), Teams[Entities[entity].Team].Provider);
    }

    private IEnumerable<ScheduledTurn> GetScheduledActions(IEnumerable<EntityUid> entities)
    {
        // Small optimization to avoid getting a new environment for each entity
        var env = GetEnvironment();
        return entities.Select(entity => new ScheduledTurn(entity, 10000 / new StatQuery
        {
            Subject = entity,
            Stat = StatName.Spd,
        }.Calculate(env), Teams[Entities[entity].Team].Provider));
    }

    private void ExecuteShardLink(ShardLinkDecision decision, IAction action, BattleEnvironment env)
    {
        var state = new LinkResolutionState(action.Actor, [
            new TargetingContext
            {
                Target = decision.MainTarget,
                Rank = 0,
            },
        ], [], 0);

        // You can submit a shard link that contains unusable shards,
        // but if said shards don't become usable by the time
        // they need to be executed, the shard link stops.
        foreach (var shard in decision.Link.Select(_registryManager.GetShard).TakeWhile(s => s.IsUsable(state, env)))
        {
            shard.Resolve(ref state, env, _commandBuilder, _rng);
            state = state with
            {
                CurrentShardIndex = state.CurrentShardIndex + 1,
            };
        }
    }

    private bool ExecuteConsumable(ConsumableDecision decision, IAction action, BattleEnvironment env)
    {
        var consumable = _registryManager.GetConsumable(decision.Consumable);
        var instance = Entities[action.Actor].Consumables[decision.Consumable];

        if (instance.Cooldown != 0 || instance.UseCount >= consumable.MaxUses) return false;

        consumable.Resolve(action.Actor, decision.Target, env, _commandBuilder);
        instance.UseCount += 1;
        instance.Cooldown = consumable.Cooldown;
        return true;
    }
}
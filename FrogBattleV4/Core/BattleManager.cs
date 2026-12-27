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

/// <summary>
/// Manages a battle between two or more teams until at most one team has members left alive.
/// </summary>
public sealed partial class BattleManager
{
    private readonly SeededBattleRng _rng;
    private readonly TurnScheduler _scheduler;
    private readonly CommandResolver _commandResolver;
    private CommandBuilder _commandBuilder;

    private BattleManager(ImmutableDictionary<EntityUid, EntityInstance> entities,
        ImmutableDictionary<TeamUid, TeamInstance> teams)
    {
        CreationTime = DateTime.UtcNow.Ticks;
        _rng = new SeededBattleRng(CreationTime.GetHashCode());
        _scheduler = new TurnScheduler();
        _commandResolver = new CommandResolver(this);
        _commandBuilder = new CommandBuilder();

        Entities = entities;
        Teams = teams;
    }

    public ImmutableDictionary<EntityUid, EntityInstance> Entities { get; private set; }
    public ImmutableDictionary<TeamUid, TeamInstance> Teams { get; private set; }

    public long CreationTime { get; }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        // TODO (Nova): incomplete
        foreach (var turn in GetScheduledActions(Entities.Keys))
        {
            _scheduler.Schedule(turn);
        }

        OnBattleStarted(new BattleStartedEventArgs { });
        IAction? previous = null;
        while (!cancellationToken.IsCancellationRequested && Teams.Count > 1 && _scheduler.MoveNext())
        {
            var env = GetEnvironment();
            var action = _scheduler.Current;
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
            await Console.Out.WriteLineAsync($"Entity {action.Actor} decided {decision.GetType().Name}",
                cancellationToken);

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
            // TODO: Rework these ^

            // Reschedule actions
            _scheduler.Schedule(new ScheduledTurn(action.Actor, 10000 / new StatQuery
            {
                Subject = action.Actor,
                Stat = StatName.Spd,
            }.Calculate(env), Teams[Entities[action.Actor].Team].Provider));
        }

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            OnBattleEnded(new BattleEndedEventArgs
            {
                Winner = Teams.Keys.Single(team => Teams[team].GetOnFieldMembers()
                    .Any(entity => !Entities[entity].Downed)),
            });
        }
        catch (InvalidOperationException exception)
        {
            // No element satisfies the condition in 'predicate'.
            // -or-
            // More than one element satisfies the condition in 'predicate'.
            // -or-
            // The source sequence is empty.
            throw new InvalidOperationException("There was not a single team who won the battle.", exception)
            {
                Data =
                {
                    [string.Join('.', nameof(BattleManager), nameof(RunAsync), "TeamsDictionary")] = Teams,
                },
            };
        }
    }

    /// <summary>
    /// Returns a new battle environment populated with the current entities and teams, and no subjective modifiers.
    /// </summary>
    /// <returns>A new <see cref="BattleEnvironment"/> instance.</returns>
    public BattleEnvironment GetEnvironment()
    {
        return new BattleEnvironment(Entities, Teams, [ /*TODO*/]);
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
        foreach (var shard in decision.Link.Select(shard => BuiltInRegistries.ShardRegistry[shard])
                     .TakeWhile(s => s.IsUsable(state, env)))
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
        var consumable = BuiltInRegistries.ConsumableRegistry[decision.Consumable];
        var instance = Entities[action.Actor].Consumables[decision.Consumable];

        if (instance.Cooldown != 0 || instance.UseCount >= consumable.MaxUses) return false;

        consumable.Resolve(action.Actor, decision.Target, env, _commandBuilder);
        instance.UseCount += 1;
        instance.Cooldown = consumable.Cooldown;
        return true;
    }
}
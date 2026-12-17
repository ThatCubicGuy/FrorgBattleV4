using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Modifiers;
using FrogBattleV4.Core.Decisions;

namespace FrogBattleV4.Core.Combat;

public class TeamInstance : UniquelyIdentifiable<TeamUid>
{
    private readonly List<EntityUid> _members = [];
    private readonly List<EntityUid> _offFieldMembers = [];
    private readonly Pool _manaPool = new(1000);

    public TeamInstance(IDecisionProvider playerDecisionProvider, IEnumerable<IModifierProvider>? modifiers = null)
    {
        ArgumentNullException.ThrowIfNull(playerDecisionProvider);
        Provider = playerDecisionProvider;
        Modifiers = modifiers?.ToImmutableList() ?? ImmutableList<IModifierProvider>.Empty;
    }

    public IDecisionProvider Provider { get; }
    public ImmutableList<IModifierProvider> Modifiers { get; private set; }

    public IEnumerable<EntityUid> GetOnFieldMembers() => _members;
    public IEnumerable<EntityUid> GetAllMembers() => _members.Concat(_offFieldMembers);

    public void AddMember(EntityUid entity, EntityUid? nextTo = null)
    {
        EnsureNotPresent(entity);

        if (nextTo.HasValue)
        {
            var idx = _members.IndexOf(nextTo.Value);
            if (idx < 0)
                throw new InvalidOperationException("Cannot add next to a nonexistent member.");
            _members.Insert(idx, entity);
        }
        else _members.Add(entity);
    }

    public void AddOffFieldMember(EntityUid entity)
    {
        EnsureNotPresent(entity);

        _offFieldMembers.Add(entity);
    }

    public void RemoveMember(EntityUid entity)
    {
        EnsurePresent(entity);

        _members.Remove(entity);
        _offFieldMembers.Remove(entity);
    }

    /// <summary>
    /// Returns a list of pools common for all entities on this team.
    /// </summary>
    /// <returns>A collection of key-value pairs corresponding to the common pools of this team.</returns>
    internal IEnumerable<KeyValuePair<PoolName, Pool>> GetCommonPools()
    {
        yield return new KeyValuePair<PoolName, Pool>(PoolName.Mana, _manaPool);
    }

    /// <summary>
    /// Returns a list of counters common for all entities on this team.
    /// </summary>
    /// <returns>A collection of key-value pairs corresponding to the common counters of this team.</returns>
    internal IEnumerable<KeyValuePair<CounterName, Counter>> GetCommonCounters()
    {
        // Suppress warning CA1822: Member 'GetCommonCounters' does not access instance data and can be marked as static
        _ = this;
        yield break;
    }

    private bool IsPresent(EntityUid entity)
    {
        return _members.Contains(entity) || _offFieldMembers.Contains(entity);
    }

    private void EnsurePresent(EntityUid entity)
    {
        if (!IsPresent(entity))
        {
            throw new InvalidOperationException($"Member {entity} is not present in team {Uid}.");
        }
    }

    private void EnsureNotPresent(EntityUid entity)
    {
        if (IsPresent(entity))
        {
            throw new InvalidOperationException($"Member {entity} is already present in team {Uid}.");
        }
    }
}
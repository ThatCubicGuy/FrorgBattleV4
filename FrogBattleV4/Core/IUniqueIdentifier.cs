using System;

namespace FrogBattleV4.Core;

/// <summary>
/// An object that uniquely identifies an instance from a collection
/// of other instances identified by the same type of identifier.
/// </summary>
/// <typeparam name="TSelf">The type implementing this interface.</typeparam>
public interface IUniqueIdentifier<TSelf> : IEquatable<TSelf> where TSelf : struct, IUniqueIdentifier<TSelf>;

public readonly record struct EntityUid() : IUniqueIdentifier<EntityUid>
{
    private static long _idCounter;
    private long Id { get; } = checked(++_idCounter);
    public override string ToString() => $"#{Id}";
}

public readonly record struct TeamUid() : IUniqueIdentifier<TeamUid>
{
    private static long _idCounter;
    private long Id { get; } = checked(++_idCounter);
    public override string ToString() => $"Team #{Id}";
}
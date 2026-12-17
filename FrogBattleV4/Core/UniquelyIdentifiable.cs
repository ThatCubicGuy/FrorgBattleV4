namespace FrogBattleV4.Core;

/// <summary>
/// Provides a basic implementation for objects distinguished through UIDs.
/// </summary>
/// <typeparam name="TUid">Type of the UID being used.</typeparam>
public closed class UniquelyIdentifiable<TUid> where TUid : struct, IUniqueIdentifier<TUid>
{
    public TUid Uid { get; } = new();
    public override string ToString() => $"ID #{Uid}";
    public sealed override int GetHashCode() => Uid.GetHashCode();
    public sealed override bool Equals(object? obj) => obj is UniquelyIdentifiable<TUid> id && Uid.Equals(id.Uid);
}
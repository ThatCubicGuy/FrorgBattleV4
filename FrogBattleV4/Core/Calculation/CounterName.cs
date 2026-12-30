using System.Text.Json.Serialization;
using FrogBattleV4.JsonDeserialization;

namespace FrogBattleV4.Core.Calculation;

/// <summary>
/// Represents an identifier for a counter.
/// </summary>
/// <param name="Identifier">The identifier to wrap.</param>
/// <completionlist cref="CounterName"/>
[JsonConverter(typeof(ExpandableEnumConverter<CounterName>))]
public readonly record struct CounterName(string Identifier) : IExpandableEnum
{
    public override string ToString() => Identifier;

    #region Common counters

    public static readonly CounterName Barrier = new(nameof(Barrier).ToSnakeCase());

    #endregion
}
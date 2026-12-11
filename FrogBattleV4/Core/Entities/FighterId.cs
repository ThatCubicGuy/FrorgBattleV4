using System.Text.Json.Serialization;
using FrogBattleV4.JsonDeserialization;

namespace FrogBattleV4.Core.Entities;

[JsonConverter(typeof(ResourceIdConverter<FighterId>))]
public readonly record struct FighterId(Identifier Value) : IResourceId
{
    public override string ToString() => Value.ToString();
    public static explicit operator FighterId(Identifier value) => new(value);
    public static implicit operator Identifier(FighterId value) => value.Value;
}
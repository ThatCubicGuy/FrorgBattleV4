using System.Text.Json.Serialization;
using FrogBattleV4.JsonDeserialization;

namespace FrogBattleV4.Core.Abilities;

[JsonConverter(typeof(ResourceIdConverter<ShardId>))]
public readonly record struct ShardId(Identifier Value) : IResourceId
{
    public override string ToString() => Value.ToString();
    public static explicit operator ShardId(Identifier value) => new(value);
    public static implicit operator Identifier(ShardId value) => value.Value;
}
using System.Text.Json.Serialization;
using FrogBattleV4.JsonDeserialization;

namespace FrogBattleV4.Core.Abilities;

[JsonConverter(typeof(ResourceIdConverter<ConsumableId>))]
public readonly record struct ConsumableId(ResourceId Value) : IResourceId
{
    public override string ToString() => Value.ToString();
    public static explicit operator ConsumableId(ResourceId value) => new(value);
    public static implicit operator ResourceId(ConsumableId value) => value.Value;
}
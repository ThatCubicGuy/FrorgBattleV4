using System.Text.Json.Serialization;
using FrogBattleV4.JsonDeserialization;

namespace FrogBattleV4.Core.Modifiers.StatusEffects;

[JsonConverter(typeof(ResourceIdConverter<StatusEffectId>))]
public readonly record struct StatusEffectId(Identifier Value) : IResourceId
{
    public override string ToString() => Value.ToString();
    public static explicit operator StatusEffectId(Identifier value) => new(value);
    public static implicit operator Identifier(StatusEffectId value) => value.Value;
}
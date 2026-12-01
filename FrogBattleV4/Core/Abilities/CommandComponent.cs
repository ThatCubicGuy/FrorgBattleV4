using System.Text.Json.Serialization;

namespace FrogBattleV4.Core.Abilities;

/// <summary>
/// Defines the base class for an object that can generate battle commands given a scope and environment.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Components.AttackComponent), "attack")]
[JsonDerivedType(typeof(Components.DebuffComponent), "debuff")]
[JsonDerivedType(typeof(Components.HealingComponent), "heal")]
[JsonDerivedType(typeof(Components.BuffComponent), "buff")]
public abstract class CommandComponent
{
    public abstract void GenerateCommands(ResolutionScope scope, BattleEnvironment env, CommandBuilder builder);
}
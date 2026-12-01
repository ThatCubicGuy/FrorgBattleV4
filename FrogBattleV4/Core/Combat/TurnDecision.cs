using System;
using System.Collections.Immutable;
using FrogBattleV4.Core.Abilities;

namespace FrogBattleV4.Core.Combat;

/// <summary>
/// Represents a decision made during a turn.
/// </summary>
public abstract record TurnDecision;

/// <summary>
/// Represents a decision to execute a shard link on a target.
/// </summary>
/// <param name="Link">Shard link to execute.</param>
/// <param name="MainTarget">Main target to select.</param>
public sealed record ShardLinkDecision(ImmutableArray<ShardId> Link, EntityUid MainTarget) : TurnDecision;

/// <summary>
/// Represents a decision to use a consumable.
/// </summary>
/// <param name="Consumable">Consumable to use.</param>
/// <param name="Target">Target to potentially use it on.
/// Only required for consumables that target a single ally.</param>
public sealed record ConsumableDecision(ConsumableId Consumable, EntityUid Target) : TurnDecision;
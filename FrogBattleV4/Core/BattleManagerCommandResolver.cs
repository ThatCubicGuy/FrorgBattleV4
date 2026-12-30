using System;
using System.Linq;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Combat.Commands;
using FrogBattleV4.Core.Modifiers.StatusEffects;
using FrogBattleV4.Core.Registries;

namespace FrogBattleV4.Core;

public sealed partial class BattleManager
{
    private class CommandResolver(BattleManager manager) : ICommandVisitor
    {
        public void Visit(DamageCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);
            var damageData = command.Flags;
            var isCrit = manager._rng.Chance(command.CriticalChance);
            var damage = isCrit
                ? command.CriticalAmount
                : command.NormalAmount;

            manager.Entities[target].TakeDamage(damage, damageData);

            manager.OnDamageTaken(new DamageTakenEventArgs
            {
                Sender = actor,
                Target = target,
                Amount = damage,
                IsCrit = isCrit,
                Metadata = command.Metadata,
            });

            if (manager.Entities[target].Downed)
            {
                manager.OnEntityDowned(new EntityDownedEventArgs
                {
                    Sender = actor,
                    Target = target,
                });
            }
        }

        public void Visit(HealCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor);
            var wasDowned = IsDowned(target);
            var healData = command.Flags;
            var healing = command.Amount;

            manager.Entities[target].TakeHealing(healing, healData);

            manager.OnHealingReceived(new HealingReceivedEventArgs
            {
                Sender = actor,
                Target = target,
                Amount = healing,
                Flags = healData,
            });

            if (wasDowned && !IsDowned(target))
            {
                manager.OnEntityRevived(new EntityRevivedEventArgs
                {
                    Sender = actor,
                    Target = target,
                });
            }
        }

        public void Visit(MutateCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);
            var oldValue = manager.Entities[target].Pools[command.TargetPool].Value;

            manager.Entities[target].Pools[command.TargetPool].Value += command.TotalAmount;

            manager.OnPoolMutated(new PoolMutatedEventArgs
            {
                Sender = actor,
                Target = target,
                Pool = command.TargetPool,
                OldValue = oldValue,
                NewValue = manager.Entities[target].Pools[command.TargetPool].Value,
            });
        }

        public void Visit(ApplyEffectCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);
            var data = command.Data;

            if (!manager._rng.Chance(command.ApplicationChance))
            {
                manager.OnEffectResisted(new EffectResistedEventArgs
                {
                    Sender = actor,
                    Target = target,
                    EffectId = data.Effect,
                });
                return;
            }

            var definition = BuiltInRegistries.StatusEffectRegistry[data.Effect];

            manager.Entities[target].AddStatusEffect(new StatusEffectInstance(definition)
            {
                Applicant = actor,
                Holder = target,
                Id = data.Effect,
                Stacks = data.AddedStacks,
                Turns = data.InitialTurns,
            });

            manager.OnEffectApplied(new EffectAppliedEventArgs
            {
                Sender = actor,
                Target = target,
                EffectId = data.Effect,
                EffectType = definition.Type,
                Stacks = data.AddedStacks,
                Turns = data.InitialTurns,
            });
        }

        public void Visit(RemoveEffectCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);
            var data = command.Data;

            var effectsToRemove = manager.Entities[target].ActiveEffects
                .Where(effect => data.Predicate.Evaluate(effect) &&
                                 !effect.HasProperty(StatusEffectFlags.Unremovable))
                .Take(data.AmountToRemove)
                // Use ToArray() to avoid CollectionChanged exceptions at runtime
                .ToArray();

            foreach (var instance in effectsToRemove)
            {
                if (!manager.Entities[target].TryGetStatusEffect(instance.Id, out var effect)) continue;
                if (instance.HasProperty(StatusEffectFlags.RemoveStack))
                {
                    effect.Stacks -= data.RemovedStacks;
                }
                else effect.Stacks = 0;

                if (effect.ShouldRemove() && manager.Entities[target].RemoveStatusEffect(instance.Id))
                {
                    manager.OnEffectRemoved(new EffectRemovedEventArgs
                    {
                        Sender = actor,
                        Target = target,
                        EffectId = instance.Id,
                        TurnsLeft = instance.Turns,
                        Stacks = instance.Stacks,
                    });
                }
            }
        }

        public void Visit(AdvanceTurnCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);

            manager._scheduler.AdvanceEntity(target, command.AdvancePercent);

            manager.OnTurnAdvanced(new TurnAdvancedEventArgs
            {
                Sender = actor,
                Target = target,
                AdvanceAmount = command.AdvancePercent,
            });
        }

        public void Visit(EnqueueActionCommand command)
        {
            var (actor, target) = command.Relation;
            EnsureLiving(actor, target);

            manager._scheduler.EnqueueInstant(new InstantAction(target, command.Decision), command.Type);

            manager.OnActionEnqueued(new ActionEnqueuedEventArgs
            {
                Sender = actor,
                Target = target,
            });
        }

        private void EnsureLiving(params EntityUid[] entities)
        {
            if (entities.Any(IsDowned))
            {
                throw new EntityDownedException(entities.First(IsDowned));
            }
        }

        private bool IsDowned(EntityUid entity) => manager.Entities[entity].Downed;
    }
}

public class EntityDownedException(EntityUid entity)
    : ApplicationException("The given entity is downed and cannot be revived.")
{
    public EntityUid Entity { get; } = entity;
}
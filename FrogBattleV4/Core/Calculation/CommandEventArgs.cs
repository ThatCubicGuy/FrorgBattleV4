using System;

namespace FrogBattleV4.Core.Calculation;

/// <summary>
/// Represents the base class for event data relating to a battle command.
/// </summary>
public abstract class CommandEventArgs : EventArgs
{
    /// <summary>
    /// The entity which caused this event to occur.
    /// </summary>
    public required EntityUid Sender { get; init; }

    /// <summary>
    /// The entity which was targeted by this event.
    /// </summary>
    public required EntityUid Target { get; init; }

    /// <summary>
    /// Deconstructs this instance of <see cref="CommandEventArgs"/> into its sender and target.
    /// </summary>
    /// <param name="sender">The entity who caused this event.</param>
    /// <param name="target">The entity who was targeted by this event.</param>
    public void Deconstruct(out EntityUid sender, out EntityUid target)
    {
        sender = Sender;
        target = Target;
    }
}
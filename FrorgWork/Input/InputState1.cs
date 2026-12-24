using System;

namespace FrorgWork.Input;

public readonly struct InputState1
{
    private readonly InputActions _previous = InputActions.None;
    private readonly InputActions _current = InputActions.None;

    private InputState1(InputActions previous, InputActions current)
    {
        _previous = previous;
        _current = current;
    }

    /// <summary>
    /// Gets the input status for a specified action.
    /// </summary>
    /// <param name="action">Action to check.</param>
    public InputState this[InputAction action] =>
        GameInput.GetStatus(_previous.HasFlag(AsBit(action)), _current.HasFlag(AsBit(action)));

    /// <summary>
    /// Checks whether input for the given action is in a pressed position on the current frame.
    /// </summary>
    /// <param name="action">Action to check input for.</param>
    /// <returns>True if the action was pressed or held during this input frame, false otherwise.</returns>
    public bool IsPressed(InputAction action)
    {
        return this[action] is InputState.Pressed or InputState.Held;
    }

    /// <summary>
    /// Checks whether input for the given action is in a released position on the current frame.
    /// </summary>
    /// <param name="action">Action to check input for.</param>
    /// <returns>True if the action was released or idle during this input frame, false otherwise.</returns>
    public bool IsReleased(InputAction action)
    {
        return this[action] is InputState.Released or InputState.Idle;
    }

    /// <summary>
    /// Returns a new InputState with the same values as the current one except for the given action.
    /// The value of the current InputState for that action is only overridden if it is either
    /// InputState.Idle or InputState.Held, giving priority to Pressed and Released.
    /// </summary>
    /// <param name="action">Action to try overriding.</param>
    /// <param name="state">InputState to try setting it to.</param>
    /// <returns>A new InputState.</returns>
    public InputState1 With(InputAction action, InputState state)
    {
        return this[action] switch
        {
            // Idle and Held can be overridden
            InputState.Idle or InputState.Held => WithStatus(action, state),
            // Pressed and Released cannot be overridden
            InputState.Pressed or InputState.Released => this,
            _ => throw new InvalidOperationException("Unreachable."),
        };
    }

    /// <summary>
    /// Returns a copy of this struct with the input state of a specified action modified.
    /// </summary>
    /// <param name="action">Action whose input state to modify.</param>
    /// <param name="state">Value to set the action's state to.</param>
    /// <returns>A new <see cref="InputState1"/> value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="state"/> represents an invalid <see cref="InputState"/> value.
    /// </exception>
    private InputState1 WithStatus(InputAction action, InputState state)
    {
        var (previous, current) = state switch
        {
            // Unset previous and current
            InputState.Idle => (_previous & ~AsBit(action), _current & ~AsBit(action)),
            // Unset previous, set current
            InputState.Pressed => (_previous & ~AsBit(action), _current | AsBit(action)),
            // Set previous and current
            InputState.Held => (_previous | AsBit(action), _current | AsBit(action)),
            // Set previous, unset current
            InputState.Released => (_previous | AsBit(action), _current & ~AsBit(action)),
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null),
        };
        return new InputState1(previous, current);
    }

    /// <summary>
    /// Converts a value of the <see cref="InputAction"/> enum into its corresponding
    /// <see cref="InputActions"/> bit field representation.
    /// </summary>
    /// <param name="action">Value to convert.</param>
    /// <returns>A value of type <see cref="InputActions"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="action"/> is out of the range of enum <see cref="InputAction"/>.
    /// </exception>
    private static InputActions AsBit(InputAction action) => Enum.IsDefined(action)
        ? (InputActions)(1 << (int)action)
        : throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown InputAction: " + action);

    [Flags]
    private enum InputActions
    {
        None = 0,
        Confirm = 1 << InputAction.Confirm,
        Cancel = 1 << InputAction.Cancel,
        Up = 1 << InputAction.Up,
        Down = 1 << InputAction.Down,
        Left = 1 << InputAction.Left,
        Right = 1 << InputAction.Right,
        Pause = 1 << InputAction.Pause,
    }
}
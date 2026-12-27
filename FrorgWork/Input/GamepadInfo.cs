using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Input;

public class GamePadInfo(PlayerIndex playerIndex)
{
    private GamePadState _previous;
    private GamePadState _current = GamePad.GetState(playerIndex);

    /// <summary>
    /// Gets the state of the specified button.
    /// </summary>
    /// <param name="button">Button to get the state for.</param>
    public InputState this[Buttons button] =>
        (_previous.IsButtonDown(button), _current.IsButtonDown(button)) switch
        {
            (false, false) => InputState.Idle,
            (true, false) => InputState.Pressed,
            (false, true) => InputState.Released,
            (true, true) => InputState.Held,
        };

    /// <summary>
    /// Gets the index of the player that this gamepad is for.
    /// </summary>
    public PlayerIndex PlayerIndex { get; } = playerIndex;

    /// <summary>
    /// Gets the value of the left thumbstick of this gamepad.
    /// </summary>
    public Vector2 LeftThumbStick => _current.ThumbSticks.Left;

    /// <summary>
    /// Gets the value of the right thumbstick of this gamepad.
    /// </summary>
    public Vector2 RightThumbStick => _current.ThumbSticks.Right;

    /// <summary>
    /// Gets the value of the left trigger of this gamepad.
    /// </summary>
    public float LeftTrigger => _current.Triggers.Left;

    /// <summary>
    /// Gets the value of the right trigger of this gamepad.
    /// </summary>
    public float RightTrigger => _current.Triggers.Right;

    /// <summary>
    /// Gets whether this gamepad is currently connected.
    /// </summary>
    public bool IsConnected => _current.IsConnected;

    /// <summary>
    /// Updates the state information for this gamepad info.
    /// </summary>
    /// <param name="gameTime">Time elapsed since the last call to <see cref="Update(GameTime)"/>.</param>
    public void Update(GameTime gameTime)
    {
        _previous = _current;
        _current = GamePad.GetState(PlayerIndex);
    }

    /// <summary>
    /// Gets whether the specified button was just pressed on the current frame.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns>true if the specified button was just pressed on the current frame; otherwise, false.</returns>
    public bool WasButtonPressed(Buttons button)
    {
        return this[button] is InputState.Pressed;
    }

    /// <summary>
    /// Gets whether the specified button was just released on the current frame.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns>true if the specified button was just released on the current frame; otherwise, false.</returns>
    public bool WasButtonReleased(Buttons button)
    {
        return this[button] is InputState.Released;
    }

    public bool IsButtonHeld(Buttons button)
    {
        return this[button] is InputState.Held;
    }
}
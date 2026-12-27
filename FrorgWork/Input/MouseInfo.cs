using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Input;

public class MouseInfo
{
    private MouseState _previous;
    private MouseState _current = Mouse.GetState();

    /// <summary>
    /// Gets the state of the specified button.
    /// </summary>
    /// <param name="button">Button to get the state for.</param>
    public InputState this[MouseButtons button] =>
        (_previous.IsButtonDown(button), _current.IsButtonDown(button)) switch
        {
            (false, false) => InputState.Idle,
            (true, false) => InputState.Pressed,
            (false, true) => InputState.Released,
            (true, true) => InputState.Held,
        };

    /// <summary>
    /// Gets or sets the cursor's current position on screen relative to the game window.
    /// </summary>
    public Point Position => _current.Position;

    /// <summary>
    /// Gets the cursor's current x-coordinate relative to the game window.
    /// </summary>
    public int X => _current.Position.X;

    /// <summary>
    /// Gets the cursor's current y-coordinate relative to the game window.
    /// </summary>
    public int Y => _current.Position.Y;

    /// <summary>
    /// Gets the difference in mouse cursor position between the current and previous frame.
    /// </summary>
    public Point PositionDelta => _current.Position - _previous.Position;

    /// <summary>
    /// Gets the difference in the mouse cursor's x-position between the current and previous frame.
    /// </summary>
    public int XDelta => _current.Position.X - _previous.Position.X;

    /// <summary>
    /// Gets the difference in the mouse cursor's y-position between the current and previous frame.
    /// </summary>
    public int YDelta => _current.Position.Y - _previous.Position.Y;

    /// <summary>
    /// Indicates whether the mouse moved between this frame and the previous.
    /// </summary>
    public bool WasMoved => _current.Position == _previous.Position;

    /// <summary>
    /// Gets the cumulative value of the mouse scroll wheel since the start of the game.
    /// </summary>
    public int TotalScrollWheel => _current.ScrollWheelValue;

    /// <summary>
    /// Gets the value of the scroll wheel between the current and previous frame.
    /// </summary>
    public int ScrollWheelDelta => _current.ScrollWheelValue - _previous.ScrollWheelValue;

    /// <summary>
    /// Updates the state information for this mouse info.
    /// </summary>
    /// <param name="gameTime">Time elapsed since the last call to <see cref="Update(GameTime)"/>.</param>
    public void Update(GameTime gameTime)
    {
        _previous = _current;
        _current = Mouse.GetState();
    }

    /// <summary>
    /// Gets whether the specified button was just pressed on the current frame.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns>true if the specified button was just pressed on the current frame; otherwise, false.</returns>
    public bool WasButtonPressed(MouseButtons button)
    {
        return this[button] is InputState.Pressed;
    }

    /// <summary>
    /// Gets whether the specified button was just released on the current frame.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns>true if the specified button was just released on the current frame; otherwise, false.</returns>
    public bool WasButtonReleased(MouseButtons button)
    {
        return this[button] is InputState.Released;
    }

    public bool IsButtonHeld(MouseButtons mouseButton)
    {
        return this[mouseButton] is InputState.Held;
    }
}
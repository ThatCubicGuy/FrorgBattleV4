using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Input;

public class KeyboardInfo
{
    private KeyboardState _previous;
    private KeyboardState _current = Keyboard.GetState();

    /// <summary>
    /// Gets the state of the specified key.
    /// </summary>
    /// <param name="key">Key to get the state for.</param>
    public InputState this[Keys key] => (_previous.IsKeyDown(key), _current.IsKeyDown(key)) switch
    {
        (false, false) => InputState.Idle,
        (false, true) => InputState.Pressed,
        (true, false) => InputState.Released,
        (true, true) => InputState.Held,
    };

    /// <summary>
    /// Updates the state information for this keyboard info.
    /// </summary>
    /// <param name="gameTime">Time elapsed since the last call to <see cref="Update(GameTime)"/>.</param>
    public void Update(GameTime gameTime)
    {
        _previous = _current;
        _current = Keyboard.GetState();
    }

    /// <summary>
    /// Gets whether the specified key was just pressed on the current frame.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns>true if the specified key is down on the current frame and up on the previous; otherwise, false.</returns>
    public bool WasKeyPressed(Keys key)
    {
        return this[key] is InputState.Pressed;
    }

    /// <summary>
    /// Gets whether the specified key was just released on the current frame.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns>true if the specified key is up on the current frame and down on the previous; otherwise, false.</returns>
    public bool WasKeyReleased(Keys key)
    {
        return this[key] is InputState.Released;
    }

    /// <summary>
    /// Gets whether the specified key is currently idle.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns>True if the specified key has been up for at least two frames; false otherwise.</returns>
    public bool IsKeyIdle(Keys key)
    {
        return this[key] is InputState.Idle;
    }

    /// <summary>
    /// Gets whether the specified key is currently being held.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns>True if the specified key has been down for at least two frames; false otherwise.</returns>
    public bool IsKeyHeld(Keys key)
    {
        return this[key] is InputState.Held;
    }
}
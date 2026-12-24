using Microsoft.Xna.Framework;

namespace FrorgWork.Input;

/// <summary>
/// Coordinates all input handling for a game.
/// </summary>
public class InputManager
{
    public KeyboardInfo Keyboard { get; set; } = new();
    public MouseInfo Mouse { get; set; } = new();
    public GamePadInfo[] GamePads { get; set; } =
    [
        new(PlayerIndex.One),
        new(PlayerIndex.Two),
        new(PlayerIndex.Three),
        new(PlayerIndex.Four),
        new(PlayerIndex.Five),
        new(PlayerIndex.Six),
        new(PlayerIndex.Seven),
        new(PlayerIndex.Eight),
    ];

    public void Update(GameTime gameTime)
    {
        Keyboard.Update(gameTime);
        Mouse.Update(gameTime);
        foreach (var gamePad in GamePads) gamePad.Update(gameTime);
    }
}
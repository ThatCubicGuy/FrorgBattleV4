using System.ComponentModel;
using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Input;

public enum MouseButtons
{
    Left,
    Right,
    Middle,
    XButton1,
    XButton2,
}

public static class MouseButtonsExtensions
{
    public static bool IsButtonDown(this MouseState mouseState, MouseButtons button)
    {
        return button switch
        {
            MouseButtons.Left => mouseState.LeftButton,
            MouseButtons.Right => mouseState.RightButton,
            MouseButtons.Middle => mouseState.MiddleButton,
            MouseButtons.XButton1 => mouseState.XButton1,
            MouseButtons.XButton2 => mouseState.XButton2,
            _ => throw new InvalidEnumArgumentException(nameof(button), (int)button, typeof(MouseButtons)),
        } == ButtonState.Pressed;
    }
}
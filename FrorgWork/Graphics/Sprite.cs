using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// Represents a texture in a set location on screen.
/// </summary>
/// <param name="Bounds">On-screen bounds of this sprite.</param>
/// <param name="Texture">Texture that will be displayed for this sprite.</param>
public record Sprite(Rectangle Bounds, Texture2D Texture)
{
    public Sprite(Point position, Texture2D texture)
        : this(new Rectangle(position.X, position.Y, texture.Width, texture.Height), texture) { }
}
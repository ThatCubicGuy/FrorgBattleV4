#nullable enable
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// Represents a part of a texture.
/// </summary>
public readonly struct TextureRegion
{
    /// <summary>
    /// Creates a new texture region with the given coordinates and size.
    /// </summary>
    /// <param name="source">Source texture which this region belongs to.</param>
    /// <param name="x">X coordinate of the top left corner of this region.</param>
    /// <param name="y">Y coordinate of the top left corner of this region.</param>
    /// <param name="width">Width of this region, in pixels.</param>
    /// <param name="height">Height of this region, in pixels.</param>
    public TextureRegion(Texture2D source, int x, int y, int width, int height)
    {
        Bounds = new Rectangle(x, y, width, height);
        Source = source;
    }

    /// <summary>
    /// Creates a new texture region with the given bounds.
    /// </summary>
    /// <param name="source">Source texture which this region belongs to.</param>
    /// <param name="bounds">Bounds of the texture region.</param>
    public TextureRegion(Texture2D source, Rectangle bounds)
    {
        Bounds = bounds;
        Source = source;
    }

    public Point Location => Bounds.Location;
    public Point Size => Bounds.Size;
    public int Height => Bounds.Height;
    public int Width => Bounds.Width;
    public Rectangle Bounds { get; }
    public Texture2D Source { get; }

    /// <summary>
    /// Creates a new sprite from this texture region.
    /// </summary>
    /// <returns>A new <see cref="Sprite"/>.</returns>
    public Sprite ToSprite()
    {
        return new Sprite(this);
    }
}
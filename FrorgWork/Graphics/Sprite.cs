using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// Represents an individually drawable image on screen.
/// </summary>
public class Sprite
{
    /// <summary>
    /// Creates a new sprite which can be manually configured.
    /// </summary>
    public Sprite() { }

    /// <summary>
    /// Creates a new sprite from the specified texture region.
    /// </summary>
    public Sprite(TextureRegion region)
    {
        Region = region;
    }

    /// <summary>
    /// Gets or Sets the source texture region represented by this sprite.
    /// </summary>
    public TextureRegion Region { get; set; }

    /// <summary>
    /// Gets or Sets the color mask to apply when rendering this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is <see cref="Color.White"/>.
    /// </remarks>
    public Color Color { get; set; } = Color.White;

    /// <summary>
    /// Gets or Sets the amount of rotation, in radians, to apply when rendering this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is 0.0f.
    /// </remarks>
    public float Rotation { get; set; }

    /// <summary>
    /// Gets or Sets the scale factor to apply to the x- and y-axes when rendering this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is <see cref="Vector2.One"/>.
    /// </remarks>
    public Vector2 Scale { get; set; } = Vector2.One;

    /// <summary>
    /// Gets or Sets the xy-coordinate origin point, relative to the top-left corner, of this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is <see cref="Vector2.Zero"/>.
    /// </remarks>
    public Vector2 Origin { get; set; } = Vector2.Zero;

    /// <summary>
    /// Gets or Sets the sprite effects to apply when rendering this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is <see cref="SpriteEffects.None"/>.
    /// </remarks>
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;

    /// <summary>
    /// Gets or Sets the layer depth to apply when rendering this sprite.
    /// </summary>
    /// <remarks>
    /// Default value is 0.0f.
    /// </remarks>
    public float LayerDepth { get; set; }

    /// <summary>
    /// Gets the width, in pixels, of this sprite. 
    /// </summary>
    /// <remarks>
    /// Width is calculated by multiplying the width of the
    /// source texture region by the x-axis scale factor.
    /// </remarks>
    public float Width => Region.Width * Scale.X;

    /// <summary>
    /// Gets the height, in pixels, of this sprite.
    /// </summary>
    /// <remarks>
    /// Height is calculated by multiplying the height of the
    /// source texture region by the y-axis scale factor.
    /// </remarks>
    public float Height => Region.Height * Scale.Y;

    /// <summary>
    /// Gets the size in pixels of this sprite as a <see cref="Vector2"/>.
    /// </summary>
    /// <remarks>
    /// Size is calculated by multiplying the size of
    /// the source texture region by the scale factor.
    /// </remarks>
    public Vector2 Size => new(Width, Height);

    /// <summary>
    /// Gets the center of this sprite's bounds.
    /// </summary>
    public Vector2 Center => 0.5f * Size;

    /// <summary>
    /// Sets the origin of this sprite to its center.
    /// </summary>
    public void CenterOrigin()
    {
        Origin = Center;
    }
}
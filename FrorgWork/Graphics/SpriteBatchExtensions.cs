using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

public static class SpriteBatchExtensions
{
    /// <summary>
    /// Submits a texture region for drawing.
    /// </summary>
    /// <param name="batch">The sprite batch to use for drawing this texture region.</param>
    /// <param name="region">A texture region.</param>
    /// <param name="position">The drawing location on screen.</param>
    /// <param name="color">A color mask. White by default.</param>
    /// <param name="rotation">A rotation of this sprite, in radians.</param>
    /// <param name="origin">Center of the rotation and positioning. Top left (0,0) by default.</param>
    /// <param name="scale">A scaling of this sprite. 1x by default.</param>
    /// <param name="effects">Modificators for drawing. Can be combined.</param>
    /// <param name="layerDepth">A depth of the layer of this sprite. 0 by default.</param>
    public static void DrawRegion(this SpriteBatch batch,
        TextureRegion region,
        Vector2 position,
        Color color = default,
        float rotation = 0.0f,
        Vector2 origin = default,
        Vector2 scale = default,
        SpriteEffects effects = default,
        float layerDepth = 0.0f)
    {
        if (color == default) color = Color.White;
        if (scale == default) scale = Vector2.One;
        batch.Draw(region.Source, position, region.Bounds, color, rotation, origin, scale, effects, layerDepth);
    }

    /// <summary>
    /// Submit a sprite for drawing to the current batch at the specified coordinates on screen.
    /// </summary>
    /// <param name="batch">Sprite batch to draw the sprite in.</param>
    /// <param name="sprite">Sprite to draw.</param>
    /// <param name="position">On-screen position to draw the sprite at.</param>
    public static void DrawSprite(this SpriteBatch batch, Sprite sprite, Vector2 position)
    {
        batch.DrawRegion(
            sprite.Region,
            position,
            sprite.Color,
            sprite.Rotation,
            sprite.Origin,
            sprite.Scale,
            sprite.Effects,
            sprite.LayerDepth);
    }
}
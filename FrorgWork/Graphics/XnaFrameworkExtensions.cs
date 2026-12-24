using Microsoft.Xna.Framework;

namespace FrorgWork.Graphics;

public static class XnaFrameworkExtensions
{
    extension(Point source)
    {
        /// <summary>
        /// Returns the top left corner in which a rectangle of size
        /// <paramref name="source"/> needs to be placed relative to a
        /// rectangle of size <paramref name="bounds"/> at coordinates
        /// (0,0) in order for them to have the same center.
        /// </summary>
        /// <param name="bounds">Size of the rectangle to center to.</param>
        /// <returns>The top left corner of the centered rectangle, relative to (0,0).</returns>
        [System.Diagnostics.Contracts.Pure]
        public Point CenteredTo(Point bounds)
        {
            return (bounds - source) / 2;
        }
    }

    extension(Vector2 source)
    {
        /// <summary>
        /// Returns the top left corner in which a rectangle of size
        /// <paramref name="source"/> needs to be placed relative to a
        /// rectangle of size <paramref name="bounds"/> at coordinates
        /// (0,0) in order for them to have the same center.
        /// </summary>
        /// <param name="bounds">Size of the rectangle to center to.</param>
        /// <returns>The top left corner of the centered rectangle, relative to (0,0).</returns>
        [System.Diagnostics.Contracts.Pure]
        public Vector2 CenteredTo(Vector2 bounds)
        {
            return (bounds - source) / 2;
        }
    }

    extension(Rectangle source)
    {
        /// <summary>
        /// Returns a rectangle with the same size as the current
        /// but with the same center as <paramref name="bounds"/>.
        /// </summary>
        /// <param name="bounds"></param>
        /// <returns>A new rectangle with the same size, centered to the specified rectangle.</returns>
        [System.Diagnostics.Contracts.Pure]
        public Rectangle CenteredTo(Rectangle bounds)
        {
            return source with
            {
                Location = bounds.Center - source.Size / 2,
            };
        }
    }
}
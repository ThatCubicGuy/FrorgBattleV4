using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace FrorgWork.Graphics;

public readonly struct Animation
{
    public Animation(TimeSpan duration, IEnumerable<TextureRegion> frames)
    {
        Delay = duration;
        Frames = [.. frames];
    }

    /// <summary>
    /// The texture regions that make up the frames of this animation.
    /// The order of the regions within the collection is the order that the frames should be displayed in.
    /// </summary>
    public ImmutableArray<TextureRegion> Frames { get; init; } = [];

    /// <summary>
    /// The amount of time to delay between each frame before moving to the next frame for this animation.
    /// Default is 100ms.
    /// </summary>
    public TimeSpan Delay { get; init; } = TimeSpan.FromMilliseconds(100);

    /// <summary>
    /// Creates a new animated sprite using this animation.
    /// </summary>
    /// <returns>A new <see cref="AnimatedSprite"/>.</returns>
    public AnimatedSprite ToAnimatedSprite()
    {
        return new AnimatedSprite(this);
    }
}
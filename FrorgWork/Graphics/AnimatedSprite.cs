using System;
using Microsoft.Xna.Framework;

namespace FrorgWork.Graphics;

/// <summary>
/// Stores properties necessary for drawing an animated image on screen.
/// </summary>
public class AnimatedSprite : Sprite
{
    private TimeSpan _elapsedFrameTime;
    private int _currentFrame;

    /// <summary>
    /// Creates an uninitialized <see cref="AnimatedSprite"/>.
    /// </summary>
    public AnimatedSprite() { }

    /// <summary>
    /// Creates a new animated sprite with the given animation.
    /// </summary>
    /// <param name="animation">Animation to attach to this animated sprite.</param>
    public AnimatedSprite(Animation animation) : base(animation.Frames[0])
    {
        Animation = animation;
    }

    public Animation Animation
    {
        get;
        set
        {
            _elapsedFrameTime = TimeSpan.Zero;
            field = value;
            _currentFrame = 0;
            Region = field.Frames[0];
        }
    }

    /// <summary>
    /// Updates this animated sprite.
    /// </summary>
    /// <param name="gameTime">A snapshot of the game timing values provided by the framework.</param>
    public void Update(GameTime gameTime)
    {
        _elapsedFrameTime += gameTime.ElapsedGameTime;

        if (_elapsedFrameTime >= Animation.Delay)
        {
            _elapsedFrameTime -= Animation.Delay;

            // Set value and check overflow in one operation
            if ((_currentFrame += 1) >= Animation.Frames.Length)
            {
                _currentFrame = 0;
            }

            Region = Animation.Frames[_currentFrame];
        }
    }
}
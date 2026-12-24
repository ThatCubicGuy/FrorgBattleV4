using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Scenes;

public abstract class GameScene(FrorgGameBase game) : DrawableGameComponent(game)
{
    /// <summary>
    /// Gets the frorg game instance to which this game scene is attached.
    /// </summary>
    protected new FrorgGameBase Game { get; } = game;
    protected SpriteBatch SpriteBatch { get; private set; }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        base.LoadContent();
    }
}
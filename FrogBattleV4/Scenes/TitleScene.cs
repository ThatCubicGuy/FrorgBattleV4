using System.Diagnostics.CodeAnalysis;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class TitleScene(FrorgGameBase game) : GameScene(game)
{
    [AllowNull] private SpriteBatch _spriteBatch;

    [MemberNotNull(nameof(_spriteBatch))]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        base.LoadContent();
    }

    public override void Update(GameTime gameTime)
    {
        if (Game.WasInputPressed(Keys.F))
        {
            EndScene(new NonTitleScene(Game));
        }
        else if (Game.WasInputPressed(Keys.Escape))
        {
            Game.Exit();
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Maroon);
        _spriteBatch.Begin();
        _spriteBatch.DrawString(Game.GameFont, "This is the title screen!",
            Game.Window.ClientBounds.Size.ToVector2() * 0.5f, Color.White);
        _spriteBatch.End();
    }

    protected override void Dispose(bool disposing)
    {
        _spriteBatch.Dispose();
        base.Dispose(disposing);
    }
}
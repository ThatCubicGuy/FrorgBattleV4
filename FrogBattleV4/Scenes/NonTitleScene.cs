using System.Diagnostics.CodeAnalysis;
using FrogBattleV4.Core;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class NonTitleScene(FrorgGameBase game) : GameScene(game)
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
            EndScene(new TitleScene(Game));
        }
        else if (Game.WasInputPressed(Keys.X))
        {
            EndScene(new BattleSelectScene(Game));
        }

        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Navy);
        _spriteBatch.Begin();
        _spriteBatch.DrawString(Game.GameFont, "This is NOT the title screen!",
            Game.Window.ClientBounds.Size.ToVector2() * 0.5f, Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        _spriteBatch.Dispose();
        base.Dispose(disposing);
    }
}
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class BattleEndedScene(FrorgGameBase game, Core.TeamUid winner) : GameScene(game)
{
    public override void Update(GameTime gameTime)
    {
        if (Game.WasInputPressed(Keys.Escape))
        {
            Game.Exit();
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MediumVioletRed);
        SpriteBatch.Begin();
        SpriteBatch.DrawString(Game.GameFont, $"WINNER: {winner}", new Vector2(30, 40), Color.White);
        SpriteBatch.End();
    }
}
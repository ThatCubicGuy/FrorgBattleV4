using System.Threading.Tasks;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Calculation;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class BattleScene(FrorgGameBase game, BattleManager battleManager) : GameScene(game)
{
    private readonly UI.Decider _decider = new();
    private Task _battleTask = null!;

    /// <summary>
    /// Indicates whether the battle in this scene has completed.
    /// </summary>
    public bool Completed => _battleTask.IsCompleted;

    public override void Initialize()
    {
        _battleTask = battleManager.RunAsync();
        base.Initialize();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (Game.WasInputPressed(Keys.Escape))
        {
            EndScene(new TitleScene(Game));
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        SpriteBatch.Begin();

        var pos = new Vector2(0, 0);
        byte colValue = 0;
        foreach (var team in battleManager.Teams.Values)
        {
            colValue += 1;
            var color = new Color(
                (byte)(((colValue >> 0) & 1) * byte.MaxValue),
                (byte)(((colValue >> 1) & 1) * byte.MaxValue),
                (byte)(((colValue >> 2) & 1) * byte.MaxValue),
                byte.MaxValue);
            SpriteBatch.DrawString(Game.GameFont, team.Uid.ToString(), pos, color);
            pos.Y += 20;
            foreach (var member in team.GetAllMembers())
            {
                var entity = battleManager.Entities[member];

                SpriteBatch.DrawString(Game.GameFont,
                    $"- {entity.Uid.ToString()}: HP {entity.Pools[PoolName.Hp]:R}",
                    pos, color);
                pos.Y += 20;
            }
        }

        if (_decider.CurrentRequest is not null)
        {
            var (user, env) = _decider.CurrentRequest;
            pos = new Vector2(20, 160);
            foreach (var shard in env.GetShards(user))
            {
                
            }
        }

        SpriteBatch.End();
    }
}
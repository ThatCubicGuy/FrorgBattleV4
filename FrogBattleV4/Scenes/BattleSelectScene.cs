using System;
using System.Diagnostics.CodeAnalysis;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Registries;
using FrogBattleV4.UI;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class BattleSelectScene(FrorgGameBase game) : GameScene(game)
{
    private readonly Decider _decider = new();
    [AllowNull] private BattleManager.Builder _builder;
    [AllowNull] private SpriteBatch _spriteBatch;
    private string? _error;

    public override void Initialize()
    {
        base.Initialize();
        _builder = BattleManager.GetBuilder();
    }

    protected override void LoadContent()
    {
        base.LoadContent();
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void UnloadContent()
    {
        base.UnloadContent();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        try
        {
            if (Game.WasInputPressed(Keys.A))
            {
                var fighters = BuiltInRegistries.FighterRegistry.Entries;
                _builder.AddMember((FighterId)fighters[0].Entry);
            }
            else if (Game.WasInputPressed(Keys.Z))
            {
                var fighters = BuiltInRegistries.FighterRegistry.Entries;
                _builder.AddMember((FighterId)fighters[1].Entry);
            }
            else if (Game.WasInputPressed(Keys.Enter))
            {
                EndScene(new BattleScene(Game, _builder.Build()));
            }
            else if (Game.WasInputPressed(Keys.T))
            {
                _builder.AddTeam(_decider);
            }
            else return;

            _error = null;
        }
        catch (Exception e)
        {
            _error = e.Message;
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);
        _spriteBatch.Begin();
        _spriteBatch.DrawString(Game.GameFont, _builder.ToString(), new Vector2(20, 20), Color.White);
        if (_error is not null)
        {
            _spriteBatch.DrawString(Game.GameFont, _error, new Vector2(10, 0), Color.Crimson);
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
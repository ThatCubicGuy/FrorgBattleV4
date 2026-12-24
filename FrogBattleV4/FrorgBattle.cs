#nullable disable
using System;
using System.Linq;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.Core.Registries;
using FrogBattleV4.UI;
using FrorgWork;
using FrorgWork.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace FrogBattleV4;

/// <summary>
/// The FrorgBattleV4 game class.
/// </summary>
public class FrorgBattle() : FrorgGameBase("FrorgBattleV4", 640, 480, false)
{
    /// <summary>
    /// The default namespace for FrorgBattleV4.
    /// </summary>
    public const string DefaultNamespace = "frorgbattle";

    private readonly Decider _battleDecider = new();
    private Sprite _cell;
    private AnimatedSprite _hover;
    private Vector2 _pos = Vector2.Zero;

    // Non-graphical resources and initialization
    protected override void Initialize()
    {
        Console.Out.WriteLine("Starting FrorgBattle...");
        BuiltInRegistries.Initialize();
        RootRegistry.Instance.Freeze();

        CurrentScene = new BattleScene(this, BattleManager.GetBuilder()
            .AddTeam(_battleDecider)
            .AddMembers(BuiltInRegistries.FighterRegistry.Entries.Select(key => (FighterId)key.Entry))
            .AddTeam(_battleDecider)
            .AddMembers(BuiltInRegistries.FighterRegistry.Entries.Select(key => (FighterId)key.Entry))
            .Build());
        // Components.Add(CurrentScene);

        base.Initialize();
    }

    // Graphical resources only
    protected override void LoadContent()
    {
        base.LoadContent();

        _cell = Atlas.CreateSprite("cell");
        _hover = Atlas.CreateAnimatedSprite("hover");

        // ReSharper disable once StringLiteralTypo
        var song = Content.Load<Song>("sounds/lexycat_lovewire-at-11pm");

        // Audio.PlaySong(song);
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        _hover.Update(gameTime);
        CheckKeyboardInput();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);

        SpriteBatch.Begin();

        SpriteBatch.DrawString(GameFont, Window.ClientBounds.Size.ToString(), new Vector2(50, 50), Color.White);
        SpriteBatch.DrawSprite(_cell, _pos);
        SpriteBatch.DrawSprite(_hover, _pos with { X = _pos.X + _cell.Width + 10 });

        SpriteBatch.End();
        base.Draw(gameTime);
    }

    private void CheckKeyboardInput()
    {
        var input = Input.Keyboard;
        var speed = 4.0f;
        if (input.IsKeyHeld(Keys.Space)) speed += 6.0f;
        if (input.WasKeyPressed(Keys.Escape)) Exit();
        if (input.IsKeyHeld(Keys.W) || input.IsKeyHeld(Keys.Up)) _pos.Y -= speed;
        if (input.IsKeyHeld(Keys.S) || input.IsKeyHeld(Keys.Down)) _pos.Y += speed;
        if (input.IsKeyHeld(Keys.A) || input.IsKeyHeld(Keys.Left)) _pos.X -= speed;
        if (input.IsKeyHeld(Keys.D) || input.IsKeyHeld(Keys.Right)) _pos.X += speed;
    }
}
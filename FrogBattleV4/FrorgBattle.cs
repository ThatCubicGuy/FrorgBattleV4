#nullable disable
using System;
using System.IO;
using FrogBattleV4.Core.Registries;
using FrogBattleV4.Scenes;
using FrogBattleV4.UI;
using FrorgWork;
using Microsoft.Xna.Framework;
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
    private Vector2 _pos = Vector2.Zero;

    // Non-graphical resources and initialization
    protected override void Initialize()
    {
        Console.Out.WriteLine("Starting FrorgBattle...");
        BuiltInRegistries.Initialize();
        RootRegistry.Instance.Freeze();

        Localization.LoadTranslationFile(Path.Join(Content.RootDirectory, "lang", "en_us.json"));
        Console.Out.WriteLine("Translation file loaded successfully.");

        base.Initialize();
    }

    // Graphical resources only
    protected override void LoadContent()
    {
        base.LoadContent();

        CurrentScene = new TitleScene(this);
        CurrentScene.Initialize();
        Components.Add(CurrentScene);

        Atlas.CreateSprite("cell");
        Atlas.CreateAnimatedSprite("hover");

        // ReSharper disable once StringLiteralTypo
        var song = Content.Load<Song>("sounds/lexycat_lovewire-at-11pm");

        // Audio.PlaySong(song);
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Purple);

        base.Draw(gameTime);
    }
}
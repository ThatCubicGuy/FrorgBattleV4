#nullable disable
using System.Diagnostics.CodeAnalysis;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Registries;
using FrogBattleV4.UI;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4;

/// <summary>
/// The FrorgBattleV4 game class.
/// </summary>
public class FrorgBattle() : FrorgGameBase("FrorgBattleV4", 640, 480, false)
{
    [NotNull] private Texture2D _spritesheet;
    [NotNull] private SpriteFont _font;
    private BattleManager _battleManager;
    private Decider _battleDecider;

    /// <summary>
    /// The default namespace for FrorgBattleV4.
    /// </summary>
    public const string DefaultNamespace = "frorgbattle";

    // Non-graphical resources and initialization
    protected override void Initialize()
    {
        _battleDecider = new Decider(this);

        BuiltInRegistries.Initialize();
        RootRegistry.Instance.Freeze();

        base.Initialize();
    }

    // Graphical resources only
    protected override void LoadContent()
    {
        // _spritesheet = Content.Load<Texture2D>("textures/gui/spritesheet");
        _font = Content.Load<SpriteFont>("textures/fonts/default");

        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);

        SpriteBatch.Begin();

        var pos = Vector2.Zero;
        foreach (var item in BuiltInRegistries.ShardRegistry.EnumerateEntries())
        {
            SpriteBatch.DrawString(_font, item.Entry.ToString(), pos, Color.White);
            pos.Y += 20;
        }

        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
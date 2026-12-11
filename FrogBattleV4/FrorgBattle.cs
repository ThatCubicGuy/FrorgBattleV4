#nullable disable
using FrogBattleV4.Core;
using FrogBattleV4.Core.Entities;
using FrogBattleV4.UI;
using FrorgWork;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrogBattleV4;

public class FrorgBattle : FrorgGameBase
{
    private Texture2D _spritesheet;
    private Core.BattleManager _battleManager;

    public FrorgBattle() : base("FrorgBattleV4", 640, 480, false)
    {
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        var decider = new Decider(this);
        _battleManager = Core.BattleManager.GetBuilder()
            .AddTeam(decider)
            .AddMember(new FighterId(new Identifier("fighter1")))
            .Build();
    }

    protected override void LoadContent()
    {
        _spritesheet = Content.Load<Texture2D>("textures/gui/spritesheet");

        base.LoadContent();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);

        base.Draw(gameTime);
    }
}
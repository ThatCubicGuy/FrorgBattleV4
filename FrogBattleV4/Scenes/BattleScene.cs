using System;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Calculation;
using FrogBattleV4.Core.Combat;
using FrorgWork;
using FrorgWork.Menus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FrogBattleV4.Scenes;

public class BattleScene(FrorgGameBase game, BattleManager battleManager) : GameScene(game)
{
    [AllowNull] private Task _battleTask;
    private TeamUid _winner;
    private RectangularMenu<ShardId>? _shardMenu;
    private ImmutableArray<EntityUid> _enemyTargets;
    private int _targetIndex;

    /// <summary>
    /// Indicates whether the battle in this scene has completed.
    /// </summary>
    public bool Completed => _battleTask.IsCompleted;

    public override void Initialize()
    {
        void OnBattleManagerOnDamageTaken(object? sender, DamageTakenEventArgs args)
        {
            Console.Out.WriteLine(
                $"{args.Target} took {args.Amount}{(args.IsCrit ? " CRIT" : "")} damage from {args.Sender}");
        }

        void BattleManagerOnBattleEnded(object? sender, BattleEndedEventArgs e)
        {
            _winner = e.Winner;
            Console.Out.WriteLine($"Winner is {_winner}");
        }

        battleManager.DamageTaken += OnBattleManagerOnDamageTaken;
        battleManager.BattleEnded += BattleManagerOnBattleEnded;
        _battleTask = battleManager.RunAsync();
        base.Initialize();
    }

    public override void Update(GameTime gameTime)
    {
        if (Game.WasInputPressed(Keys.Escape))
        {
            EndScene(new TitleScene(Game));
        }

        if (Completed)
        {
            switch (_battleTask.Status)
            {
                case TaskStatus.RanToCompletion:
                    EndScene(new BattleEndedScene(Game, _winner));
                    break;
                case TaskStatus.Canceled:
                    break;
                case TaskStatus.Faulted:
                    EndScene(new TitleScene(Game));
                    break;
            }
        }

        foreach (var team in battleManager.Teams.Values)
        {
            if (team.Provider is UI.Decider decider)
            {
                if (decider.CurrentRequest is not null && _shardMenu is null)
                {
                    var (user, env) = decider.CurrentRequest;
                    _shardMenu = new RectangularMenu<ShardId>(Game, 4, 3, env.GetShards(user))
                    {
                        RowOffset = 10,
                        ColumnOffset = 20,
                    };
                    _shardMenu.MoveTo(new Point(20, 160)).Initialize();
                    _shardMenu.SelectionFinished += ShardMenuOnSelectionFinished;
                    _enemyTargets = [.. env.GetEnemies(user)];
                    _targetIndex = 0;

                    void ShardMenuOnSelectionFinished(object? sender, ImmutableArray<ShardId> e)
                    {
                        _shardMenu = null;
                        Console.Out.WriteLine("Used shard link: " + string.Join(", ", e));
                        decider.Decide(new ShardLinkDecision(e, _enemyTargets[_targetIndex]));
                    }
                }

                break;
            }
        }

        if (_shardMenu is not null)
        {
            _shardMenu.Update(gameTime);
        }

        if (!_enemyTargets.IsDefaultOrEmpty && Game.WasInputPressed(Keys.Space))
        {
            _targetIndex = (_targetIndex + 1) % _enemyTargets.Length;
        }
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkSlateBlue);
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
                var text = $"- {entity.Uid.ToString()}: HP {entity.Pools[PoolName.Hp]:R}";
                if (!_enemyTargets.IsDefaultOrEmpty)
                {
                    if (entity.Uid == (team.Provider as UI.Decider)?.CurrentRequest?.User)
                    {
                        text += " X";
                    }

                    if (entity.Uid == _enemyTargets[_targetIndex])
                    {
                        text += " <--";
                    }
                }

                text = entity.ActiveEffects.Aggregate(text, (current, effect) => current + ' ' + effect);

                SpriteBatch.DrawString(Game.GameFont, text, pos, color);
                pos.Y += 20;
            }
        }

        if (_shardMenu is not null)
        {
            _shardMenu.Draw(gameTime);
            var text = "Shard menu available";
            var font = Game.GameFont;
            SpriteBatch.DrawString(font, text,
                Game.Window.ClientBounds.Size.ToVector2() - font.MeasureString(text), Color.White);
            if (Game.IsInputHeld(Keys.H))
            {
                GraphicsDevice.Clear(Color.DarkSlateGray);
            }
        }

        SpriteBatch.End();
    }
}
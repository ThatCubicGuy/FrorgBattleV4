using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using FrorgWork.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// A selectable menu containing cells of identical size.
/// </summary>
public class RectangularMenu<TItems>(FrorgGameBase game, int rows, int columns, IEnumerable<TItems> items)
    : DrawableGameComponent(game)
{
    private readonly ImmutableArray<TItems> _items = [.. items];
    private readonly List<TItems> _selectedItems = [];
    private readonly TaskCompletionSource<ImmutableArray<TItems>> _allSelectionsTcs = new();
    private TaskCompletionSource<TItems> _nextSelection = new();

    private SpriteBatch _spriteBatch;
    private Texture2D _cursorTexture;
    private Texture2D _cellTexture;
    private Point _location;

    public bool Focused { get; set; }
    public int CurrentIndex => SelectedRow * Columns + SelectedColumn;

    public int SelectedRow
    {
        get;
        set => field = int.Clamp(value, 0, Rows - 1);
    }

    public int SelectedColumn
    {
        get;
        set => field = int.Clamp(value, 0, Columns - 1);
    }

    public int Rows { get; } = rows;
    public int Columns { get; } = columns;

    public Task<TItems> WaitNextSelection() => _nextSelection.Task;
    public Task<ImmutableArray<TItems>> WaitAllSelections() => _allSelectionsTcs.Task;

    public void HandleInput(InputAction inputAction)
    {
        if (!Focused) return;
        switch (inputAction)
        {
            case InputAction.Confirm:
                OnSelected();
                break;
            case InputAction.Cancel:
                Focused = false;
                OnSelectionFinished();
                break;
            case InputAction.Up:
                SelectedRow -= 1;
                break;
            case InputAction.Down:
                SelectedRow += 1;
                break;
            case InputAction.Left:
                SelectedColumn -= 1;
                break;
            case InputAction.Right:
                SelectedColumn += 1;
                break;
            case InputAction.Pause:
                Focused = false;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(inputAction), inputAction, null);
        }

        if (CurrentIndex >= _items.Length)
        {
            SelectedColumn = _items.Length % Columns - 1;
        }
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _cellTexture = game.Content.Load<Texture2D>("textures/gui/Cell");
        _cursorTexture = game.Content.Load<Texture2D>("textures/gui/Cursor");

        base.LoadContent();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        for (var i = 0; i < _items.Length; i++)
        {
            var position = (_location + _cellTexture.Bounds.Size * TableCoords(i)).ToVector2();
            _spriteBatch.Draw(i == CurrentIndex
                    ? _cursorTexture
                    : _cellTexture,
                position,
                _cellTexture.Bounds,
                Color.White,
                0.0f,
                Vector2.Zero,
                Vector2.One,
                SpriteEffects.None,
                0.0f);
            continue;
            _spriteBatch.DrawString(null /*TODO*/,
                _items[i]
                    .ToString(),
                position,
                Color.White,
                0.0f,
                Vector2.Zero,
                Vector2.One,
                SpriteEffects.None,
                0.0f);
        }

        base.Draw(gameTime);
    }

    private Point TableCoords(int index) => new(index % Columns, index / Columns);

    private void OnSelected()
    {
        var item = _items[CurrentIndex];
        _selectedItems.Add(item);
        _nextSelection.SetResult(item);
        _nextSelection = new TaskCompletionSource<TItems>();
    }

    private void OnSelectionFinished()
    {
        Focused = false;
        OnSelected();
        _allSelectionsTcs.SetResult([.. _selectedItems]);
    }
}
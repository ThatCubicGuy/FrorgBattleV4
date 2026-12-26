using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FrorgWork.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// A selectable menu containing cells of identical size, arranged in a rectangular grid.
/// </summary>
[Experimental("FRORG002", Message = "Menus are currently being worked on and are subject to full reworks.")]
public class RectangularMenu<TItems>(FrorgGameBase game, int rows, int columns, IEnumerable<TItems> items)
    : DrawableGameComponent(game)
{
    private readonly SpriteFont _font = game.GameFont;
    private readonly ImmutableArray<TItems> _items = [.. items];
    private readonly List<TItems> _selectedItems = [];
    private readonly TaskCompletionSource<ImmutableArray<TItems>> _allSelectionsTcs = new();
    private TaskCompletionSource<TItems> _nextSelectionTcs = new();

    private readonly Sprite _cursor = game.Atlas.GetRegion("cursor").ToSprite();
    private readonly Sprite _cell = game.Atlas.GetRegion("cell").ToSprite();
    private SpriteBatch _spriteBatch;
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

    public Task<TItems> WaitNextSelection() => _nextSelectionTcs.Task;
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

    /// <summary>
    /// Moves the menu to the specified location.
    /// Returns this instance for fluent initialization.
    /// </summary>
    /// <param name="location">Location to move the menu to.</param>
    /// <returns>This instance.</returns>
    public RectangularMenu<TItems> MoveTo(Point location)
    {
        _location = location;
        return this;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        base.LoadContent();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        foreach (var action in Enum.GetValues<InputAction>())
        {
            if (GameInput.GetState()[action] == InputState.Pressed)
            {
                HandleInput(action);
            }
        }
    }

    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        for (var i = 0; i < _items.Length; i++)
        {
            var text = _items[i].ToString();
            var size = _font.MeasureString(text);
            // Compute the position of the sprite based on the current index
            // MenuLocation + (TextureSize * (Column, Row))
            var position = (_location + _cell.Region.Size * TableCoords(i)).ToVector2();
            _spriteBatch.DrawSprite(i == CurrentIndex
                    ? _cursor
                    : _cell,
                position);
            _spriteBatch.DrawString(_font,
                _items[i]
                    .ToString(),
                position,
                Color.Black,
                0.0f,
                _cell.Center,
                Vector2.One,
                SpriteEffects.None,
                0.0f);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _spriteBatch.Dispose();
        }

        base.Dispose(disposing);
    }

    private Point TableCoords(int index) => new(index % Columns, index / Columns);

    private void OnSelected()
    {
        var item = _items[CurrentIndex];
        _selectedItems.Add(item);
        _nextSelectionTcs.SetResult(item);
        _nextSelectionTcs = new TaskCompletionSource<TItems>();
    }

    private void OnSelectionFinished()
    {
        Focused = false;
        OnSelected();
        _allSelectionsTcs.SetResult([.. _selectedItems]);
    }
}
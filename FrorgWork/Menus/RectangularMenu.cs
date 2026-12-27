using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using FrorgWork.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FrorgWork.Menus;

/// <summary>
/// A selectable menu containing cells of identical size, arranged in a rectangular grid.
/// </summary>
public class RectangularMenu<TItems>(FrorgGameBase game, int rows, int columns, IEnumerable<TItems> items)
    : DrawableGameComponent(game)
{
    private readonly SpriteFont _font = game.GameFont;
    private readonly ImmutableArray<TItems> _items = [.. items];
    private readonly List<TItems> _selectedItems = [];

    private Sprite _cursor;
    private Sprite _cell;
    private SpriteBatch _spriteBatch;
    private Point _location;

    public event EventHandler LostFocus;
    public event EventHandler<TItems> Selected;
    public event EventHandler<ImmutableArray<TItems>> SelectionFinished;

    public bool Focused
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            if (!field)
            {
                LostFocus?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// The distance in pixels between each row of cells in the menu.
    /// </summary>
    public int RowOffset { get; set; }

    /// <summary>
    /// The distance in pixels between each column of cells in the menu.
    /// </summary>
    public int ColumnOffset { get; set; }

    /// <summary>
    /// Gets the size of the borders between each cell of the menu.
    /// </summary>
    public Point Margin => new(ColumnOffset, RowOffset);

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

    public override void Initialize()
    {
        base.Initialize();
        _cell = game.Atlas.GetRegion("cell").ToSprite();
        _cursor = game.Atlas.GetAnimation("hover").ToAnimatedSprite();
        _cell.Scale *= 2;
        _cursor.Scale *= 2;
        Focused = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        base.LoadContent();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        HandleKeyboardInput();
    }

    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        for (int i = 0; i < _items.Length; i++)
        {
            // Compute the position of the sprite based on the current index
            // MenuLocation + (TextureSize * (Column, Row))
            var position = (_location + (_cell.Size.ToPoint() + Margin) * TableCoords(i)).ToVector2();
            _spriteBatch.DrawSprite(i == CurrentIndex
                    ? _cursor
                    : _cell,
                position);
            var text = Localization.GetTranslation(_items[i].ToString());
            var size = _font.MeasureString(text);
            _spriteBatch.DrawString(_font,
                text,
                position + _cell.Size / 2,
                Color.Black,
                0.0f,
                _cell.Center,
                Vector2.One,
                SpriteEffects.None,
                0.0f);
        }

        _cell.Color = Color.DimGray;
        for (int i = _items.Length; i < Rows * Columns; i++)
        {
            var position = (_location + (_cell.Size.ToPoint() + Margin) * TableCoords(i)).ToVector2();
            _spriteBatch.DrawSprite(_cell, position);
        }
        _cell.Color = Color.White;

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

    private void HandleKeyboardInput()
    {
        if (!Focused) return;
        bool[] pressed =
        [
            game.WasInputPressed(Keys.Z),
            game.WasInputPressed(Keys.X),
            game.WasInputPressed(Keys.Up),
            game.WasInputPressed(Keys.Down),
            game.WasInputPressed(Keys.Left),
            game.WasInputPressed(Keys.Right),
        ];
        switch (pressed)
        {
            case [true, ..]: // Confirm (Z)
                OnSelected(_items[CurrentIndex]);
                break;
            case [_, true, ..]: // Cancel (X)
                Focused = false;
                OnSelectionFinished([.. _selectedItems]);
                break;
            case [_, _, var up, var down, _, _] when up != down:
                if (up) SelectedRow -= 1;
                else SelectedRow += 1;
                break;
            case [.., var left, var right] when left != right:
                if (left) SelectedColumn -= 1;
                else SelectedColumn += 1;
                break;
        }

        if (CurrentIndex >= _items.Length)
        {
            SelectedColumn = _items.Length % Columns - 1;
            SelectedRow = _items.Length / Rows;
        }
    }

    private Point TableCoords(int index) => new(index % Columns, index / Columns);

    private void OnSelected(TItems item)
    {
        Console.Out.WriteLine($"Selected: {item} at {TableCoords(CurrentIndex)}");
        _selectedItems.Add(item);
        Selected?.Invoke(this, item);
    }

    private void OnSelectionFinished(ImmutableArray<TItems> items)
    {
        Focused = false;
        OnSelected(items[^1]);
        Console.Out.WriteLine("Finished selection");
        SelectionFinished?.Invoke(this, items);
    }
}
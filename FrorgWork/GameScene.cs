using System;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork;

/// <summary>
/// Represents a single scene of a FrorgGame, and defines the next one.
/// </summary>
public abstract class GameScene : DrawableGameComponent
{
    private readonly TaskCompletionSource<GameScene> _nextSceneTcs = new();
    [DisallowNull] private GameScene _nextScene;

    /// <summary>
    /// Initializes the <see cref="Content"/> and <see cref="Game"/>
    /// properties of this <see cref="GameScene"/>.
    /// </summary>
    /// <param name="game">FrorgGame which this scene will be attached to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="game"/> was null.</exception>
    protected GameScene([NotNull] FrorgGameBase game) : base(game)
    {
        ArgumentNullException.ThrowIfNull(game);
        Content = new ContentManager(game.Content.ServiceProvider)
        {
            RootDirectory = game.Content.RootDirectory,
        };
        Game = game;
    }

    /// <summary>
    /// Indicates whether this scene has ended and the game can move onto the next scene.
    /// </summary>
    public bool HasEnded { get; private set; }

    /// <summary>
    /// Indicates whether this scene has been disposed of.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <summary>
    /// Gets the ContentManager used for loading scene-specific assets.
    /// </summary>
    /// <remarks>
    /// Assets loaded through this ContentManager will be automatically unloaded when this scene ends.
    /// </remarks>
    protected ContentManager Content { get; }

    /// <summary>
    /// Gets the frorg game instance to which this game scene is attached.
    /// </summary>
    protected new FrorgGameBase Game { get; }

    /// <summary>
    /// Gets a sprite batch used for this game scene.
    /// </summary>
    protected SpriteBatch SpriteBatch { get; private set; }

    /// <summary>
    /// If this scene has ended, gets the scene that should be transitioned to.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The current scene has not yet ended.
    /// </exception>
    [Pure]
    [return: NotNull]
    public GameScene GetNextScene()
    {
        return _nextScene ?? throw new InvalidOperationException("The next scene was not available.");
    }

    /// <summary>
    /// Gets an awaitable that will complete when the next scene is available.
    /// </summary>
    /// <returns>
    /// A <see cref="Task&lt;GameScene&gt;"/> that will
    /// supply the next scene when this scene has ended.
    /// </returns>
    public Task<GameScene> GetNextSceneAsync()
    {
        return _nextSceneTcs.Task;
    }

    /// <summary>
    /// Marks the current scene as finished.
    /// </summary>
    /// <param name="nextScene">Scene that the current one should transition to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="nextScene"/> was null.</exception>
    protected void EndScene([NotNull] GameScene nextScene)
    {
        ArgumentNullException.ThrowIfNull(nextScene);
        _nextScene = nextScene;
        _nextSceneTcs.SetResult(nextScene);
        HasEnded = true;
    }

    /// <summary>
    /// Initializes this game scene.
    /// </summary>
    /// <remarks>Calls <see cref="LoadContent()"/>.</remarks>
    public override void Initialize()
    {
        Console.Out.WriteLine($"Initializing {GetType().Name}...");
        base.Initialize();
    }

    /// <summary>
    /// Loads necessary content for this game scene.
    /// </summary>
    /// <remarks>Place a call to base.LoadContent() before custom loading logic in implementing members.</remarks>
    protected override void LoadContent()
    {
        Console.Out.WriteLine($"Loading {GetType().Name}...");
        SpriteBatch = new SpriteBatch(GraphicsDevice);
    }

    /// <summary>
    /// Unloads content used by this game scene.
    /// </summary>
    /// <remarks>Place a call to base.UnloadContent() after custom unloading logic in implementing members.</remarks>
    protected override void UnloadContent()
    {
        Console.Out.WriteLine($"Unloading {GetType().Name}...");
        Content.Unload();
    }

    public abstract override void Update(GameTime gameTime);
    public abstract override void Draw(GameTime gameTime);

    /// <summary>
    /// Shuts down this game scene.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            SpriteBatch.Dispose();
            Content.Dispose();
        }

        IsDisposed = true;
        Console.Out.WriteLine($"Disposed {GetType().Name}? {disposing}");
    }
}
#nullable disable
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork;

/// <summary>
/// Base class for most games in the Frorgchise.
/// </summary>
public class FrorgGameBase : Game
{
    private readonly GraphicsDeviceManager _graphicsDeviceManager;

    protected SpriteBatch SpriteBatch { get; private set; }
    protected GameScene CurrentScene { get; set; }

    /// <summary>
    /// Creates the game instance.
    /// </summary>
    /// <param name="title">The title to display in the title bar of the game window.</param>
    /// <param name="width">The initial width, in pixels, of the game window.</param>
    /// <param name="height">The initial height, in pixels, of the game window.</param>
    /// <param name="fullScreen">Indicates if the game should start in fullscreen mode.</param>
    public FrorgGameBase(string title, int width, int height, bool fullScreen)
    {
        _graphicsDeviceManager = new GraphicsDeviceManager(this);
        _graphicsDeviceManager.PreferredBackBufferWidth = width;
        _graphicsDeviceManager.PreferredBackBufferHeight = height;
        _graphicsDeviceManager.IsFullScreen = fullScreen;
        _graphicsDeviceManager.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
        Window.Title = title;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);

        base.LoadContent();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SpriteBatch.Dispose();
            _graphicsDeviceManager.Dispose();
        }

        base.Dispose(disposing);
    }
}
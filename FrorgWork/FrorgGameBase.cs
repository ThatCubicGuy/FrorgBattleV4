using FrorgWork.Audio;
using FrorgWork.Graphics;
using FrorgWork.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork;

/// <summary>
/// Base class for most games in the Frorgchise.
/// </summary>
public class FrorgGameBase : Game
{
    private readonly GraphicsDeviceManager _graphicsDeviceManager;

    public TextureAtlas Atlas { get; private set; }
    public SpriteFont GameFont { get; private set; }
    protected SpriteBatch SpriteBatch { get; private set; }
    protected GameScene CurrentScene { get; set; }

    /// <summary>
    /// Gets a reference to the input management system.
    /// </summary>
    public InputManager Input { get; private set; }

    /// <summary>
    /// Gets a reference to the audio control system.
    /// </summary>
    public AudioController Audio { get; private set; }

    /// <summary>
    /// Creates the game instance.
    /// </summary>
    /// <param name="title">The title to display in the title bar of the game window.</param>
    /// <param name="width">The initial width, in pixels, of the game window.</param>
    /// <param name="height">The initial height, in pixels, of the game window.</param>
    /// <param name="fullScreen">Indicates if the game should start in fullscreen mode.</param>
    public FrorgGameBase(string title, int width, int height, bool fullScreen)
    {
        _graphicsDeviceManager = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = width,
            PreferredBackBufferHeight = height,
            GraphicsProfile = GraphicsProfile.HiDef,
            IsFullScreen = fullScreen,
            SupportedOrientations = DisplayOrientation.Default,
            HardwareModeSwitch = true,
        };

        Window.Title = title;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Input = new InputManager();
        Audio = new AudioController();
    }

    /// <summary>
    /// Switches the game scene to a new scene.
    /// </summary>
    /// <param name="scene"></param>
    public void ChangeScene(GameScene scene)
    {
        // TODO: Safer scene switching
        if (!ReferenceEquals(CurrentScene, scene))
        {
            CurrentScene = scene;
        }
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        GameFont = Content.Load<SpriteFont>("fonts/default");
        Atlas = TextureAtlas.FromFile(Content, "tags/spritesheet.xml");
        System.Console.Out.WriteLine("Successfully loaded spritesheet.");

        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        // Dispose of the audio controller.
        Audio.Dispose();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update(gameTime);
        Audio.Update(gameTime);
        base.Update(gameTime);

        if (CurrentScene.HasEnded)
        {
            Components.Remove(CurrentScene);

            if (!CurrentScene.IsDisposed)
            {
                CurrentScene.Dispose();
            }

            CurrentScene = CurrentScene.GetNextScene();
            Components.Add(CurrentScene);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SpriteBatch?.Dispose();
            _graphicsDeviceManager.Dispose();
        }

        base.Dispose(disposing);
    }
}
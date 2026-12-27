using FrorgWork.Audio;
using FrorgWork.Graphics;
using FrorgWork.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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
    protected InputManager Input { get; private set; }

    /// <summary>
    /// Gets a reference to the audio control system.
    /// </summary>
    protected AudioController Audio { get; private set; }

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
        Content.RootDirectory = "assets";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        Input = new InputManager();
        Audio = new AudioController();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        SpriteBatch = new SpriteBatch(GraphicsDevice);
        GameFont = Content.Load<SpriteFont>("fonts/default");
        Atlas = TextureAtlas.FromFile(Content, "tags/spritesheet.xml");
        System.Console.Out.WriteLine("Successfully loaded spritesheet.");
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

    /// <summary>
    /// Gets whether the specified key was just pressed on the current frame.
    /// </summary>
    /// <param name="key">Keyboard key to check.</param>
    /// <returns>
    /// True if <paramref name="key"/> is pressed on the current
    /// frame and released on the previous, false otherwise.
    /// </returns>
    public bool WasInputPressed(Keys key) => Input.Keyboard.WasKeyPressed(key);

    /// <summary>
    /// Gets whether the specified gamepad button was just pressed on the current frame.
    /// </summary>
    /// <param name="button">Gamepad button to check.</param>
    /// <returns>
    /// True if <paramref name="button"/> is pressed on the current
    /// frame and released on the previous, false otherwise.
    /// </returns>
    public bool WasInputPressed(Buttons button) => Input.GamePads[0].WasButtonPressed(button);

    /// <summary>
    /// Gets whether the specified mouse button was just pressed on the current frame.
    /// </summary>
    /// <param name="mouseButton">Mouse button to check.</param>
    /// <returns>
    /// True if <paramref name="mouseButton"/> is pressed on the current
    /// frame and released on the previous, false otherwise.
    /// </returns>
    public bool WasInputPressed(MouseButtons mouseButton) => Input.Mouse.WasButtonPressed(mouseButton);

    /// <summary>
    /// Gets whether the specified key has been held for two frames or more.
    /// </summary>
    /// <param name="key">Keyboard key to check.</param>
    /// <returns>
    /// True if <paramref name="key"/> is pressed both on
    /// the current frame and on the previous, false otherwise.
    /// </returns>
    public bool IsInputHeld(Keys key) => Input.Keyboard.IsKeyHeld(key);

    /// <summary>
    /// Gets whether the specified gamepad button has been held for two frames or more.
    /// </summary>
    /// <param name="button">Gamepad button to check.</param>
    /// <returns>
    /// True if <paramref name="button"/> is pressed both on
    /// the current frame and on the previous, false otherwise.
    /// </returns>
    public bool IsInputHeld(Buttons button) => Input.GamePads[0].IsButtonHeld(button);

    /// <summary>
    /// Gets whether the specified mouse button has been held for two frames or more.
    /// </summary>
    /// <param name="mouseButton">Mouse button to check.</param>
    /// <returns>
    /// True if <paramref name="mouseButton"/> is pressed both on
    /// the current frame and on the previous, false otherwise.
    /// </returns>
    public bool IsInputHeld(MouseButtons mouseButton) => Input.Mouse.IsButtonHeld(mouseButton);
}
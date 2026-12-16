using Aetherfall.Client.Gfx;
using Aetherfall.Client.Screens;
using Aetherfall.Client.Ui;
using CardGame.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Aetherfall.Client;

/// <summary>The MonoGame application: owns the virtual 1600x900 canvas, input, and the active screen.</summary>
public sealed class App : Microsoft.Xna.Framework.Game
{
    public const int VW = 1600, VH = 900;

    private readonly GraphicsDeviceManager _gdm;
    private RenderTarget2D _canvas = null!;
    private Gx _draw = null!;
    private readonly InputState _input = new();
    private Screen _screen = null!;
    private Rectangle _viewport;
    private readonly string? _shotDir;
    private int _shotStage, _frames;
    private float _shotTimer;

    public CardDatabase Db { get; } = CardDatabase.Default;
    public Gx Painter => _draw;
    public InputState Input => _input;
    public bool QuitRequested { get; set; }
    public Random Random { get; } = new();

    public App(string? screenshotDir = null)
    {
        _shotDir = screenshotDir;
        _gdm = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1440,
            PreferredBackBufferHeight = 810,
            SynchronizeWithVerticalRetrace = true,
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        Window.Title = "Aetherfall - A Trading Card Game";
        Window.TextInput += (_, e) => _input.Typed.Add(e.Character);
    }

    protected override void Initialize()
    {
        var mode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        if (mode.Width < 1500 || mode.Height < 880)
        {
            _gdm.PreferredBackBufferWidth = (int)(mode.Width * 0.92);
            _gdm.PreferredBackBufferHeight = (int)(_gdm.PreferredBackBufferWidth * 9 / 16.0);
            _gdm.ApplyChanges();
        }
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _draw = new Gx(GraphicsDevice);
        _canvas = new RenderTarget2D(GraphicsDevice, VW, VH, false, SurfaceFormat.Color, DepthFormat.None);
        _screen = new MainMenuScreen(this);
        _screen.OnEnter();
    }

    public void Go(Screen s)
    {
        _screen = s;
        s.OnEnter();
    }

    private Point ToVirtual(Point p) =>
        new((int)((p.X - _viewport.X) * (float)VW / Math.Max(1, _viewport.Width)),
            (int)((p.Y - _viewport.Y) * (float)VH / Math.Max(1, _viewport.Height)));

    protected override void Update(GameTime gameTime)
    {
        if (QuitRequested) { Exit(); return; }
        ComputeViewport();
        _input.Active = IsActive || _shotDir is not null;
        _input.Update(Mouse.GetState(), Keyboard.GetState(), ToVirtual);
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _screen.Update(dt, _input);
        _input.EndFrame();
        if (_shotDir is not null) RunShotScript(dt);
        base.Update(gameTime);
    }

    private void ComputeViewport()
    {
        int w = GraphicsDevice.PresentationParameters.BackBufferWidth, h = GraphicsDevice.PresentationParameters.BackBufferHeight;
        float s = MathF.Min(w / (float)VW, h / (float)VH);
        int vw = (int)(VW * s), vh = (int)(VH * s);
        _viewport = new Rectangle((w - vw) / 2, (h - vh) / 2, vw, vh);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_canvas);
        GraphicsDevice.Clear(Gfx.Gx.Bg);
        _draw.Sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp);
        _screen.Draw(_draw);
        _draw.Sb.End();
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _draw.Sb.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp);
        _draw.Sb.Draw(_canvas, _viewport, Color.White);
        _draw.Sb.End();
        _frames++;
        base.Draw(gameTime);
    }

    // ---------------------------------------------------------------- screenshot / smoke script

    public void SaveCanvas(string path)
    {
        using var fs = File.Create(path);
        _canvas.SaveAsPng(fs, VW, VH);
    }

    /// <summary>Headless-friendly smoke run: visits each screen, saves a PNG of each, then exits.</summary>
    private void RunShotScript(float dt)
    {
        _shotTimer += dt;
        if (_shotTimer < 0.35f) return;
        _shotTimer = 0;
        Directory.CreateDirectory(_shotDir!);
        string Name(string n) => Path.Combine(_shotDir!, n + ".png");
        switch (_shotStage++)
        {
            case 0: SaveCanvas(Name("1-menu")); Go(new DeckSelectScreen(this)); break;
            case 1: SaveCanvas(Name("2-deck-select")); Go(new DeckBuilderScreen(this, PremadeDecks.All[0].Clone())); break;
            case 2: SaveCanvas(Name("3-deck-builder")); Go(new HowToPlayScreen(this)); break;
            case 3: SaveCanvas(Name("4-how-to-play")); Go(new MatchScreen(this, PremadeDecks.All[0], PremadeDecks.All[3], 12345, demo: true)); break;
            case 4: case 5: case 6: case 7: case 8: case 9: case 10: case 11: case 12: case 13: case 14: break;
            case 15: SaveCanvas(Name("5-match")); break;
            case 16: SaveCanvas(Name("6-match-later")); Exit(); break;
        }
    }
}

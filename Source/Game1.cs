using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using ImGuiNET;
using ImGuiNET.SampleProgram.XNA;
using PracticeTwo.Maps;
using PracticeTwo.UI;
using PracticeTwo.Noise;
using PracticeTwo.Managers;
using PracticeTwo.Input;

namespace PracticeTwo;

public class Game1 : Game
{
    public static ImGuiRenderer ImGuiRenderer { get; private set; }

    public TextureAtlas Atlas { get; private set; }

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _texture;
    private Player _player;
    private Matrix _transform;

    private float _scale = 0.3f;
    private string _scaleString = "0.3";

    private Map _testMap;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();

        // IMGUI
        ImGuiRenderer = new ImGuiRenderer(this);
        ImGuiRenderer.RebuildFontAtlas();

    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _texture = Content.Load<Texture2D>("Art/prototype-template");
        Atlas = new TextureAtlas(_texture, GameConstants.TILE_SIZE);
        _player = new Player(Atlas.GetTile("DarkRed"));
        _testMap = new Map(Atlas);
        GridManager.SetMap(_testMap);
        // _testMap.GenerateMap(
        //     MapData.MapOne(), Vector2.Zero
        // );

        //GridManager.SetObstacles(_testMap.Obstacle.ToArray());

        GridManager.GenerateRandomMap(256, 256, 0.5f, 1234);

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        InputManager.Update(gameTime);
        DebugUi.Update(gameTime);
        
        _player.Update(gameTime);
        CalculateCamTransform();


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _transform);
        _testMap.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);
        _spriteBatch.End();

        // Debug ui draw
        ImGuiRenderer.BeforeLayout(gameTime);

        ImGui.Begin("PLAYER_DEBUG");
        ImGui.Text($"POS: {_player.Position / GameConstants.TILE_SIZE}");
        ImGui.End();

        DebugUi.Draw(gameTime);

        // Finish drawing debug ui
        ImGuiRenderer.AfterLayout();

        base.Draw(gameTime);
    }

    private void RegenerateTest()
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(256, 256, _scale, 101230);
        _testMap.GenerateRandomMap(noiseMap);
    }

    private void CalculateCamTransform()
    {
        float dx = (_graphics.PreferredBackBufferWidth * 0.5f) - _player.Position.X;
        float dy = (_graphics.PreferredBackBufferHeight * 0.5f) - _player.Position.Y;
        _transform = Matrix.CreateTranslation(dx, dy, 0);
    }
}

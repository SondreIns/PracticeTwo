using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using ImGuiNET.SampleProgram.XNA;
using PracticeTwo.Maps;
using PracticeTwo.UI;
using PracticeTwo.Input;
using System;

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

    private int _seed;
    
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
        DebugUi.SetPlayer(_player);

        _seed = new Random().Next(10000, 99999);
        DebugUi.Seed = _seed;
        ChunkManager.SetGenInfo(_seed, 0.01f, 0);

        ChunkManager.GenerateAllChunks(Atlas, 32, 0.01f, _seed, 0, Vector2.Zero, _player);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        InputManager.Update(gameTime);
        DebugUi.Update();
        
        _player.Update(gameTime);
        CalculateCamTransform();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _transform);

        ChunkManager.Draw(_spriteBatch, GetDrawRect());
        _player.Draw(_spriteBatch);
        
        _spriteBatch.End();

        // Debug ui draw
        ImGuiRenderer.BeforeLayout(gameTime);

        DebugUi.Draw(gameTime, Atlas);

        // Finish drawing debug ui
        ImGuiRenderer.AfterLayout();
        base.Draw(gameTime);
    }

    private Rectangle GetDrawRect()
    {
        int topLeftX = (int)_player.Position.X - (int)(_graphics.PreferredBackBufferWidth * 0.5f);
        int topLeftY = (int)_player.Position.Y - (int)(_graphics.PreferredBackBufferHeight * 0.5f);
        return new Rectangle(topLeftX, topLeftY, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
    }

    private void CalculateCamTransform()
    {
        float dx = (_graphics.PreferredBackBufferWidth * 0.5f) - _player.Position.X;
        float dy = (_graphics.PreferredBackBufferHeight * 0.5f) - _player.Position.Y;
        _transform = Matrix.CreateTranslation(dx, dy, 0);
    }
}

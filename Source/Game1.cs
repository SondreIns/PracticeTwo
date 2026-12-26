using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using ImGuiNET;
using ImGuiNET.SampleProgram.XNA;
using PracticeTwo.Maps;
using PracticeTwo.UI;
using PracticeTwo.Managers;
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

    private Map _testMap;

    private Chunk _chunk1, _chunk2, _chunk3, _chunk4, _chunk5, _chunk6, _chunk7, _chunk8, _chunk9;
    private int _r;
    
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
        _testMap = new Map(Atlas);
        GridManager.SetMap(_testMap);

        _r = new Random().Next(0, 10000);
        DebugUi.Seed = _r;
        GridManager.GenerateRandomMap(256, 256, 0.01f, _r, 0, 0, 0);
        ChunkManager.SetGenInfo(_r, 0.01f);

        // _chunk1 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, Vector2.Zero, Vector2.Zero, Vector2.Zero);
        // _chunk2 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(-16, -16), new Vector2(-16, -16), new Vector2(-1, -1));
        // _chunk3 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(0, -16), new Vector2(0, -16), new Vector2(0, -1));
        // _chunk4 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(16, -16), new Vector2(16, -16), new Vector2(1, -1));
        // _chunk5 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(-16, 0), new Vector2(-16, 0), new Vector2(-1, 0));
        // _chunk6 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(16, 0), new Vector2(16, 0), new Vector2(1, 0));
        // _chunk7 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(-16, 16), new Vector2(-16, 16), new Vector2(-1, 1));
        // _chunk8 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(0, 16), new Vector2(0, 16), new Vector2(0, 1));
        // _chunk9 = GridManager.GenerateChunk(Atlas, 16, 0.01f, _r, new Vector2(16, 16), new Vector2(16, 16), new Vector2(1, 1));

        // ChunkManager.Chunks = [_chunk1, _chunk2, _chunk3, _chunk4, _chunk5, _chunk6, _chunk7, _chunk8, _chunk9];
        ChunkManager.GenerateAllChunks(Atlas, 8, 0.01f, _r, Vector2.Zero);
        ChunkManager.UpdateCurrentChunk(ChunkManager.CurrentChunk, _player);

        //_player.SetNewPos(GridManager.GetValidStartPos(256, 256));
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
        //_testMap.Draw(_spriteBatch);

        ChunkManager.Draw(_spriteBatch);

        _player.Draw(_spriteBatch);
        _spriteBatch.End();

        // Debug ui draw
        ImGuiRenderer.BeforeLayout(gameTime);

        DebugUi.Draw(gameTime);

        // Finish drawing debug ui
        ImGuiRenderer.AfterLayout();

        base.Draw(gameTime);
    }

    private void CalculateCamTransform()
    {
        float dx = (_graphics.PreferredBackBufferWidth * 0.5f) - _player.Position.X;
        float dy = (_graphics.PreferredBackBufferHeight * 0.5f) - _player.Position.Y;
        _transform = Matrix.CreateTranslation(dx, dy, 0);
    }
}

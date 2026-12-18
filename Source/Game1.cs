using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Graphics;

namespace PracticeTwo;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _testTex;
    private Player _player;
    private Sprite _wallTest;

    private Matrix _transform;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _testTex = Content.Load<Texture2D>("Art/tilemap_packed");

        Sprite playerSprite = new Sprite(_testTex, 16, new Vector2(11, 7));
        _player = new Player(playerSprite);

        _wallTest = new Sprite(_testTex, 16, Vector2.Zero);

        GridManager.WalkableTile = new Sprite(_testTex, 16, Vector2.Zero);
        GridManager.ObstacleTile = new Sprite(_testTex, 16, new Vector2(2, 2));
        
    }

    protected override void Update(GameTime gameTime)
    {
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _player.Update(gameTime);
        CalculateCamTransform();


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _transform);
        _wallTest.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void CalculateCamTransform()
    {
        float dx = (_graphics.PreferredBackBufferWidth * 0.5f) - _player.Position.X;
        float dy = (_graphics.PreferredBackBufferHeight * 0.5f) - _player.Position.Y;
        _transform = Matrix.CreateTranslation(dx, dy, 0);
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;

namespace PracticeTwo.Graphics;

public class Sprite
{
    private readonly Texture2D _sprite;
    private readonly int _size;
    private KeyboardState _keyboard;

    private const float MOVEMENT_SPEED = 300;

    public Vector2 Origin { get; private set; }
    public Rectangle Region { get; private set; }
    public Vector2 Position { get; private set; }

    public Sprite(Texture2D sprite, int size, Vector2 origin)
    {
        _sprite = sprite;
        _size = size;

        Origin = origin * GameConstants.TILE_SIZE;
        Region = new Rectangle((int)Origin.X, (int)Origin.Y, _size, _size);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, Position, Region, Color.White, 0.0f, Vector2.Zero, GameConstants.SCALE, SpriteEffects.None, 0);
    }

    public void Update(GameTime gameTime)
    {
        Position += Direction() * MOVEMENT_SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    private Vector2 Direction()
    {

        _keyboard = Keyboard.GetState();
        Vector2 dir = Vector2.Zero;
        if(_keyboard.IsKeyDown(Keys.W)) dir.Y = -1;
        if(_keyboard.IsKeyDown(Keys.A)) dir.X = -1;
        if(_keyboard.IsKeyDown(Keys.S)) dir.Y = 1;
        if(_keyboard.IsKeyDown(Keys.D)) dir.X = 1;


        if(dir != Vector2.Zero) dir.Normalize();

       return dir;
    }
}
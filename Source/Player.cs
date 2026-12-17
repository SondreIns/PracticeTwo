using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;
using PracticeTwo.Graphics;

namespace PracticeTwo;

public class Player
{
    private const float MOVEMENT_SPEED = 200;
    private Sprite _sprite;
    private Vector2 _position;

    public Vector2 Position => _position * GameConstants.SCALE;

    public Player(Sprite sprite)
    {
        _sprite = sprite;
        _position = new Vector2(4, 4) * GameConstants.TILE_SIZE;
    }

    public void Update(GameTime gameTime)
    {
        _position += Direction() * MOVEMENT_SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position);
    }

    private Vector2 Direction()
    {

        KeyboardState keyboard = Keyboard.GetState();
        Vector2 dir = Vector2.Zero;
        if (keyboard.IsKeyDown(Keys.W)) dir.Y = -1;
        if (keyboard.IsKeyDown(Keys.A)) dir.X = -1;
        if (keyboard.IsKeyDown(Keys.S)) dir.Y = 1;
        if (keyboard.IsKeyDown(Keys.D)) dir.X = 1;


        if (dir != Vector2.Zero) dir.Normalize();

        return dir;
    }
}
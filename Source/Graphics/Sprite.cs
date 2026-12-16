using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PracticeTwo.Graphics;

public class Sprite
{
    private readonly Texture2D _sprite;
    private readonly int _size;

    public Vector2 Origin { get; private set; }
    public Rectangle Region { get; private set; }

    public Sprite(Texture2D sprite, int size, Vector2 origin)
    {
        _sprite = sprite;
        _size = size;

        Origin = origin;
        Region = new Rectangle((int)Origin.X, (int)Origin.Y, _size, _size);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, new Vector2(0,0), Region, Color.White, 0.0f, new Vector2(0,0), 2.0f, SpriteEffects.None, 0);
    }


}
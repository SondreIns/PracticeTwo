using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;

namespace PracticeTwo.Graphics;

public class Sprite
{
    private readonly Texture2D _sprite;
    private readonly int _size;

    public Vector2 Origin { get; private set; }
    public Rectangle Region { get; private set; }
    private Vector2 _position;
    public Vector2 Position => _position * GameConstants.SCALE * GameConstants.TILE_SIZE;

    public bool Walkable { get; set; } = true;

    public Sprite(Texture2D sprite, int size, Vector2 origin)
    {
        _sprite = sprite;
        _size = size;

        Origin = origin * GameConstants.TILE_SIZE;
        Region = new Rectangle((int)Origin.X, (int)Origin.Y, _size, _size);
    }

    public void SetTilePosition(Vector2 position) => _position = position;

    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        spriteBatch.Draw(_sprite, position, Region, Color.White, 0.0f, Vector2.Zero, GameConstants.SCALE, SpriteEffects.None, 0);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sprite, Position, Region, Color.White, 0.0f, Vector2.Zero, GameConstants.SCALE, SpriteEffects.None, 0);
    }
}
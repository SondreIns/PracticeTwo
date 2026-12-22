using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;

namespace PracticeTwo.Graphics;

public class Sprite
{
    private readonly Texture2D _sprite;
    private readonly Rectangle _sourceRectangle;

    public Sprite()
    {
        
    }
    
    public Sprite(Texture2D texture)
    {
        _sprite = texture;
        _sourceRectangle = new Rectangle(0, 0, GameConstants.TILE_SIZE, GameConstants.TILE_SIZE);
    }

    public Sprite(Texture2D texture, Rectangle sourceRectangle)
    {
        _sprite = texture;
        _sourceRectangle = sourceRectangle;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        spriteBatch.Draw(_sprite, position, _sourceRectangle, Color.White);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position, Color colour)
    {
        spriteBatch.Draw(_sprite, position, _sourceRectangle, colour);
    }

}
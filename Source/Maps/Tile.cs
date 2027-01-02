using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;
using PracticeTwo.Graphics;

namespace PracticeTwo.Maps;

public class Tile
{
    private Sprite _sprite;
    public Vector2 Position { get; private set; }
    public TileType TileType { get; private set; }
    private Color _colour;
    private Rectangle _drawBounds;

    public Tile(Sprite sprite, Vector2 position, TileType tileType)
    {
        _sprite = sprite;
        SetTile(position, tileType);
    }

    public void SetTile(Vector2 position, TileType tileType)
    {
        Position = position;
        TileType = tileType;
        SetColour();
        _drawBounds = GetDrawBounds();
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle drawRect)
    {
        if(drawRect.Intersects(_drawBounds))
            _sprite.Draw(spriteBatch, Position * GameConstants.TILE_SIZE, _colour);
    }

    public void DebugDraw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position * GameConstants.TILE_SIZE, Color.Red);
    }

    public Rectangle GetDrawBounds()
    {
        return new Rectangle((int)Position.X * GameConstants.TILE_SIZE, (int)Position.Y * GameConstants.TILE_SIZE, GameConstants.TILE_SIZE, GameConstants.TILE_SIZE);
    }

    private void SetColour()
    {
        switch (TileType)
        {
            case TileType.Ocean:
                _colour = new Color(76, 47, 238);
                break;
            case TileType.Water:
                _colour = new Color(91, 41, 255);
                break;
            case TileType.Beach:
                _colour = new Color(215, 231, 4);
                break;
            case TileType.Grass:
                _colour = new Color(0, 235, 35);
                break;
            case TileType.TundraGrass:
                _colour = new Color(193, 242, 69);
                break;
            case TileType.Rock:
                _colour = new Color(117, 117, 117);
                break;
            case TileType.Mountain:
                _colour = new Color(176, 176, 176);
                break;
            default:
                _colour = Color.White;
                break;
        }
    }

}
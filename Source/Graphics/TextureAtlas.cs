using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;

namespace PracticeTwo.Graphics;

public class TextureAtlas
{
    private readonly Texture2D _texture;
    private readonly int _tileSize;

    private Dictionary<string, Vector2> _regionMapping;

    public int Width => _texture.Width;
    public int Height => _texture.Height;
    public int TileNum => (Width / _tileSize) * (Height / _tileSize);

    public TextureAtlas(Texture2D texture, int tileSize)
    {
        _texture = texture;
        _tileSize = tileSize;
       _regionMapping = SetupRegionMapping();
    }

    public Sprite GetTile(string tile)
    {
        int x = (int)_regionMapping[tile].X;
        int y = (int)_regionMapping[tile].Y;
        
        return new Sprite(_texture, new Rectangle(x, y, GameConstants.TILE_SIZE, GameConstants.TILE_SIZE));
    }

    private Dictionary<string, Vector2> SetupRegionMapping()
    {
        // Regions
        return new Dictionary<string, Vector2>
        {
            {"Black", Vector2.Zero},
            {"DarkGrey", new Vector2(0, 1)},
            {"LightGrey", new Vector2(0, 2)},
            {"White", new Vector2(0, 3)},
            {"DarkRed", new Vector2(0, 4)},
            {"LightRed", new Vector2(0, 5)},
            {"DarkGreen", new Vector2(0, 6)},
            {"Cyan", new Vector2(0, 7)},
            {"DarkYellow", new Vector2(1, 0)},
            {"LightYellow", new Vector2(1, 1)},
            {"Green", new Vector2(1, 2)},
            {"Purple", new Vector2(1, 3)},
            {"Brown", new Vector2(1, 4)},
            {"Yellow", new Vector2(1, 5)},
            {"TransparentOne", new Vector2(1, 6)},
            {"TransparentTwo", new Vector2(1, 7)},
            
        };   
    }

}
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
        if(!_regionMapping.ContainsKey(tile)) return new Sprite(_texture);

        int x = (int)_regionMapping[tile].X * _tileSize;
        int y = (int)_regionMapping[tile].Y * _tileSize;

        return new Sprite(_texture, new Rectangle(x, y, _tileSize, _tileSize));
    }

    private Dictionary<string, Vector2> SetupRegionMapping()
    {
        // Regions
        return new Dictionary<string, Vector2>
        {
            {"Black", Vector2.Zero},
            {"DarkGrey", new Vector2(1, 0)},
            {"LightGrey", new Vector2(2, 0)},
            {"White", new Vector2(3, 0)},
            {"DarkRed", new Vector2(4, 0)},
            {"LightRed", new Vector2(5, 0)},
            {"DarkGreen", new Vector2(6, 0)},
            {"Cyan", new Vector2(7, 0)},
            {"DarkYellow", new Vector2(0, 1)},
            {"LightYellow", new Vector2(1, 1)},
            {"Green", new Vector2(2, 1)},
            {"Purple", new Vector2(3, 1)},
            {"Brown", new Vector2(4, 1)},
            {"Yellow", new Vector2(5, 1)},
            {"TransparentOne", new Vector2(6, 1)},
            {"TransparentTwo", new Vector2(7, 1)},
            
        };   
    }

}
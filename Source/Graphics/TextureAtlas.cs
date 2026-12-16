using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PracticeTwo.Graphics;

public class TextureAtlas
{
    private readonly Texture2D _texture;
    private readonly int _tileSize;

    public int Width => _texture.Width;
    public int Height => _texture.Height;
    public int TileNum => (Width / _tileSize) * (Height / _tileSize);

    public TextureAtlas(Texture2D texture, int tileSize)
    {
        _texture = texture;
        _tileSize = tileSize;
    }

}
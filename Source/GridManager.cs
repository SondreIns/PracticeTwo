using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Graphics;

namespace PracticeTwo;

public static class GridManager
{
    public static Vector2[] Grid { get; private set; }
    public static Sprite[] Tiles { get; private set; }

    public static string[] TestGrid { get; } = ["11111111", "10000001", "10000001", "10000001", "10000001", "10000001", "10000001","11111111"];

    public static void GenerateGrid()
    {
        List<Vector2> result = new List<Vector2>();

        for(int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Vector2 tile = new Vector2(x, y);
                result.Add(tile);
            }
        }

        Grid = result.ToArray();
    }

    public static void SetupTiles(Texture2D texture)
    {
        int i = 0;
        List<Sprite> tiles = new();
        foreach(string item in TestGrid)
        {
            foreach(char c in item)
            {
                if(c.Equals('1'))
                {
                    Sprite tile = new Sprite(texture, 32, Vector2.Zero);
                    tile.SetTilePosition(Grid[i]);
                    tiles.Add(tile);
                }
                else
                {
                    Sprite tile = new Sprite(texture, 32, new Vector2(1, 2));
                    tile.SetTilePosition(Grid[i]);
                    tiles.Add(tile);
                }
                i++;
            }
        }

        Tiles = tiles.ToArray();
    }

    public static void Draw(SpriteBatch spritebatch)
    {
        foreach(Sprite tile in Tiles)
        {
            tile.Draw(spritebatch);
        }
    }
}
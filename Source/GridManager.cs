using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;

namespace PracticeTwo;

public static class GridManager
{
    public static Vector2[] Grid { get; private set; }
    public static Sprite[] Tiles { get; private set; }

    public static Sprite WalkableTile { get; set; }
    public static Sprite ObstacleTile { get; set; }

    public static void GenerateGrid()
    {
        string r0 = "11111111";
        string r1 = "10000001";
        string r2 = "10000001";
        string r3 = "11111111";

        List<Vector2> result = new List<Vector2>();

        for(int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 4; y++)
            {
                Vector2 tile = new Vector2(x, y);
                result.Add(tile);
            }
        }

        Grid = result.ToArray();
    }
}
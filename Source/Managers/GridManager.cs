using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Noise;

namespace PracticeTwo.Managers;

public static class GridManager
{
    public static Map CurrentMap { get; private set; }
    public static Dictionary<Vector2, Tile> AllTiles = new();

    public static bool IsObstacle(Vector2 pos) => AllTiles[pos].TileType == TileType.Snow;

    public static void AddToTiles(Tile tile)
    {
        AllTiles.Add(tile.Position, tile);
    }

    public static void ClearTiles() => AllTiles.Clear();

    public static void SetMap(Map map) => CurrentMap = map;

    public static void GenerateRandomMap(int width, int height, float scale, int seed)
    {
        AllTiles.Clear();
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(width, height, scale, seed);
        CurrentMap.GenerateRandomMap(noiseMap);   
    }

    public static Vector2 GetValidStartPos(int width, int height)
    {
        return Vector2.Zero;
    }
}
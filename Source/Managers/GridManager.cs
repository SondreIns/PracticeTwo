using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;
using PracticeTwo.Maps;
using PracticeTwo.Noise;

namespace PracticeTwo.Managers;

public static class GridManager
{
    public static Map CurrentMap { get; private set; }
    public static Dictionary<Vector2, Tile> AllTiles = new();

    public static bool IsObstacle(Vector2 pos) => AllTiles[pos].TileType == TileType.Ocean || AllTiles[pos].TileType == TileType.Water;

    public static void AddToTiles(Tile tile)
    {
        AllTiles.Add(tile.Position, tile);
    }

    public static void ClearTiles() => AllTiles.Clear();

    public static void SetMap(Map map) => CurrentMap = map;

    public static void GenerateRandomMap(TextureAtlas atlas, int chunkSize, float scale, int seed, int noiseType, Player player)
    {
        ChunkManager.GenerateAllChunks(atlas, chunkSize, scale, seed, noiseType, Vector2.Zero, player);
    }

    public static Chunk GenerateChunk(TextureAtlas atlas, int chunkSize, float scale, int seed, Vector2 origin, Vector2 offset, Vector2 coordinate, int noiseType)
    {
        Debug.WriteLine("GENERATECHUNK: " + noiseType);
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(chunkSize, chunkSize, scale, seed, (int)offset.X, (int)offset.Y, noiseType);
        Chunk chunk = new Chunk(atlas, chunkSize, coordinate);
        chunk.Generate(noiseMap, origin);
        return chunk;
    }

    public static void RegenerateChunk(Chunk chunk, Vector2 origin, float scale, int seed, Vector2 offset, Vector2 coordinate, int noiseType)
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(chunk.ChunkSize, chunk.ChunkSize, scale, seed, (int)offset.X, (int)offset.Y, noiseType);
        chunk.Regenerate(noiseMap, origin, coordinate);
    }

    public static Vector2 GetValidStartPos(int width, int height)
    {
        Vector2 result = new Vector2(width * 0.5f, height * 0.5f);
        while(IsObstacle(result))
        {
            result += new Vector2(16, 16);
        }

        return result;
    }
}
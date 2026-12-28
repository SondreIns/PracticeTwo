using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;
using PracticeTwo.Noise;

namespace PracticeTwo.Maps;

public static class MapGenerator
{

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
}
using Microsoft.Xna.Framework;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using PracticeTwo.Noise;
using PracticeTwo.World;

namespace PracticeTwo.Maps;

public static class MapGenerator
{
    public static Chunk GenerateChunk(TextureAtlas atlas, int chunkSize, float scale, int seed, Vector2 origin, Vector2 offset, Vector2 coordinate, int noiseType)
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(chunkSize, chunkSize, scale, seed, (int)offset.X, (int)offset.Y, noiseType);
        Chunk chunk = new Chunk(atlas, chunkSize, coordinate);
        chunk.Generate(noiseMap, origin);
        MapData.ChunkSize = chunkSize;
        BlockManager.ResetAll();
        return chunk;
    }

    public static void RegenerateChunk(Chunk chunk, Vector2 origin, float scale, int seed, Vector2 offset, Vector2 coordinate, int noiseType)
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(chunk.ChunkSize, chunk.ChunkSize, scale, seed, (int)offset.X, (int)offset.Y, noiseType);
        chunk.Regenerate(noiseMap, origin, coordinate);
    }
}
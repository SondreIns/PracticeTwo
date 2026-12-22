using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace PracticeTwo.Noise;

public static class NoiseGenerator
{
    public static float[,] GenerateNoiseMap(int width, int height, float scale, int seed, int offsetX, int offsetY)
    {
        FastNoiseLite noise = new FastNoiseLite(seed);
        noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        noise.SetFrequency(scale);
        float[,] noiseMap = new float[width, height];

        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                float xVal = x  + offsetX;
                float yVal = y  + offsetY;
                
                noiseMap[x, y] = noise.GetNoise(xVal, yVal);
            }
        }

        return noiseMap;
    }
}
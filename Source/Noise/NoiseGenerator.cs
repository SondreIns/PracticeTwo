using System.Diagnostics;

namespace PracticeTwo.Noise;

public static class NoiseGenerator
{
    public static float[,] GenerateNoiseMap(int width, int height, float scale, int seed)
    {
        FastNoiseLite noise = new FastNoiseLite(seed);
        noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        float[,] noiseMap = new float[width, height];

        if(scale <= 0) scale = 0.0001f;

        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                float xVal = x / scale;
                float yVal = y / scale;
                
                noiseMap[x, y] = noise.GetNoise(xVal, yVal);
            }
        }

        return noiseMap;
    }
}
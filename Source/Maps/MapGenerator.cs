using Microsoft.Xna.Framework;
using PracticeTwo.Noise;

namespace PracticeTwo.Maps;

public class MapGenerator
{
    public int MapWidth;
    public int MapHeight;
    public float NoiseScale;

    public void GenerateMap()
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(MapWidth, MapHeight, NoiseScale, 1234);
    }
}
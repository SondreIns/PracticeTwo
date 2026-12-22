using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Noise;

namespace PracticeTwo.Managers;

public static class GridManager
{
    public static Map CurrentMap { get; private set; }

    public static HashSet<Vector2> Obstacles = new();

    public static void SetObstacles(Vector2[] obstacles) => Obstacles = obstacles.ToHashSet();
    public static bool IsObstacle(Vector2 pos) => Obstacles.Contains(pos);

    public static void SetMap(Map map) => CurrentMap = map;

    public static void GenerateRandomMap(int width, int height, float scale, int seed)
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(width, height, scale, seed);
        CurrentMap.GenerateRandomMap(noiseMap);   
    } 

    public static void GenerateRandomMapTwo(int width, int height, float scale, int seed)
    {
        float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(width, height, scale, seed);
        CurrentMap.GenerateRandomMapTest(noiseMap);
    }
}
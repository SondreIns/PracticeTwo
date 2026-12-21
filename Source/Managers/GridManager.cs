using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace PracticeTwo.Managers;

public static class GridManager
{
    public static HashSet<Vector2> Obstacles = new();

    public static void SetObstacles(Vector2[] obstacles) => Obstacles = obstacles.ToHashSet();
    public static bool IsObstacle(Vector2 pos) => Obstacles.Contains(pos);
}
using System.Diagnostics;

namespace PracticeTwo.Data;

public static class MapData
{
    public static string[] BasicSquareMap(int x, int y)
    {
        string[] result = new string[y];
        string topWall = string.Empty;
        string bottomWall = string.Empty;

        for (int i = 0; i < x; i++)
        {
            topWall += "1";
            bottomWall += "1";
        }

        result[0] = topWall;
        result[y - 1] = bottomWall;

        for (int i = 1; i < y - 1; i++)
        {
            string s = string.Empty;
            for (int j = 0; j < x; j++)
            {
                if (j == 0 || j == x - 1)
                {
                    s += "1";
                }
                else s += "0";
            }

            result[i] = s;
        }

        return result;
    }

    public static string[] EightByEight()
    {
        return [
          "11111111",
          "10000001",
          "10000001",
          "10000001",
          "10000001",
          "10000001",
          "10000001",
          "11111111",
        ];
    }

    public static string[] MapOne()
    {
        return [
          "1111111111111111",  
          "1000000001000001",  
          "1000000001000001",  
          "1000000001000001",  
          "1000000001000001",  
          "1000000001110111",  
          "1000000001000001",  
          "1000000001000001",  
          "1000000001000001",  
          "1000000010000001",  
          "1000011110000001",  
          "1000000000000001",  
          "1000000000000001",  
          "1000000000000001",  
          "1000000000000001",  
          "1111111111111111"  
        ];
    }
}
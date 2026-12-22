using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;
using PracticeTwo.Graphics;

namespace PracticeTwo.Maps;

public class Map
{
    public Vector2[] TilePositions { get; private set; }
    public Sprite[] Tiles { get; private set; }
    public List<Vector2> Walkable { get; private set; } = new();
    public List<Vector2> Obstacle { get; private set; } = new();

    // Sprite colours for random map gen test
    private string _water = "Cyan";
    private string _grass = "Green";
    private string _highGrass = "LightYellow";
    private string _mountainLow = "LightGrey";
    private string _mountainHigh = "DarkGrey";
    private string _snow = "White";

    private readonly TextureAtlas _atlas;

    // New tiles
    public Tile[] ColTiles { get; private set; }

    public Map(TextureAtlas atlas)
    {
        _atlas = atlas;
    }

    public void GenerateMap(string[] mapData, Vector2 origin)
    {
        Random rand = new Random();
        List<Sprite> tiles = new();
        List<Vector2> positions = new();
        for(int y = 0; y < mapData.Length; y++)
        {
            for(int x = 0; x < mapData[y].Length; x++)
            {
                Sprite sprite;
                Vector2 pos = new Vector2(origin.X + x, origin.Y + y);
                if(mapData[y][x].Equals('0'))
                {
                    string spriteCol = rand.Next(0, 21) > 0 ? "LightYellow" : "DarkYellow"; 
                    sprite = _atlas.GetTile(spriteCol);
                    Walkable.Add(pos);
                }
                else
                {
                    sprite = _atlas.GetTile("Black");
                    Obstacle.Add(pos);
                }

                tiles.Add(sprite);
                positions.Add(pos);
            }
        }

        Tiles = tiles.ToArray();
        TilePositions = positions.ToArray();
    }

    public void GenerateRandomMap(float[,] noiseMap)
    {
        List<Sprite> tiles = new();
        List<Vector2> positions = new();

        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);

        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                string col = GetColour(noiseMap[x, y]);
                Sprite sprite = _atlas.GetTile(col);
                tiles.Add(sprite);
                positions.Add(new Vector2(x, y));
            }
        }

        TilePositions = positions.ToArray();
        Tiles = tiles.ToArray();
    }

    public void GenerateRandomMapTest(float[,] noiseMap)
    {
        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);
        List<Tile> tiles = new ();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Tile tile = new Tile(_atlas.GetTile(_snow), new Vector2(x, y), EvaluateHeight(noiseMap[x, y]));
                tiles.Add(tile);
            }
        }

        ColTiles = tiles.ToArray();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for(int i = 0; i < TilePositions.Length; i++)
        {
            Tiles[i].Draw(spriteBatch, TilePositions[i] * GameConstants.TILE_SIZE);
        }
    }

    public void DrawTiles(SpriteBatch spriteBatch)
    {
        foreach(Tile tile in ColTiles)
        {
            tile.Draw(spriteBatch);
        }
    }

    private TileType EvaluateHeight(float value)
    {
        switch(value)
        {
            case <= -0.65f:
                return TileType.Ocean;
            case <= -0.5f:
                return TileType.Water;
            case <= -0.4f:
                return TileType.Beach;
            case <= 0.3f:
                return TileType.Grass;
            case <= 0.5f:
                return TileType.TundraGrass;
            case <= 0.7f:
                return TileType.Rock;
            case <= 0.8f:
                return TileType.Mountain;
            default:
                return TileType.Snow;
        }
    }

    private string GetColour(float value)
    {
        if(value <= -0.7) return _water;
        if(value <= 0.4) return _grass;
        if(value <= 0.6) return _highGrass;
        if(value <= 0.7) return _mountainLow;
        if(value <= 0.8) return _mountainHigh;

        return _snow; 
    }
}
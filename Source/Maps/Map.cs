using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Graphics;
using PracticeTwo.Managers;

namespace PracticeTwo.Maps;

public class Map
{
    public Vector2[] TilePositions { get; private set; }
    private readonly TextureAtlas _atlas;

    // New tiles
    public Tile[] ColTiles { get; private set; }

    public Map(TextureAtlas atlas)
    {
        _atlas = atlas;
    }

    public void GenerateRandomMap(float[,] noiseMap)
    {
        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);
        List<Tile> tiles = new ();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Tile tile = new Tile(_atlas.GetTile("White"), new Vector2(x, y), EvaluateHeight(noiseMap[x, y]));
                tiles.Add(tile);
                GridManager.AddToTiles(tile);
            }
        }

        ColTiles = tiles.ToArray();
    }

    public Chunk GenerateChunk(float[,] noiseMap, Vector2 origin, int chunkSize, Vector2 chunkId)
    {
        Dictionary<Tile, Vector2> tiles = new Dictionary<Tile, Vector2>();
        Dictionary<Vector2, Tile> positions = new Dictionary<Vector2, Tile>();
        int chunkOffSet = chunkSize / 2;
        
        for(int y = 0; y < chunkSize; y++)
        {
            for(int x = 0; x < chunkSize; x++)
            {
                Tile tile = new Tile(_atlas.GetTile("White"), new Vector2(x - chunkOffSet, y - chunkOffSet) + origin, EvaluateHeight(noiseMap[x, y]));
                tiles.Add(tile, tile.Position);
                positions.Add(tile.Position, tile);
            }
        }

        return new Chunk(_atlas, chunkSize, tiles, positions, chunkId);
    }

    public void Draw(SpriteBatch spriteBatch)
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
            case <= -0.45f:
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
}
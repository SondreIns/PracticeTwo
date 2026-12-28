using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System.Diagnostics;

namespace PracticeTwo.Maps;

public class Chunk
{
    private readonly TextureAtlas _atlas;

    public int ChunkSize { get; private set; } = 128; 
    public Vector2 Center;
    public Vector2 ChunkCoordinate { get; private set; }
    public Dictionary<Tile, Vector2> Tiles { get; private set; }
    public Dictionary<Vector2, Tile> TilePositions { get; private set; }
    public Dictionary<Vector2, Tile> LocalTilePositions { get; private set; }
    public int Bounds => ChunkSize / 2;

    public Chunk(TextureAtlas atlas, int chunkSize, Dictionary<Tile, Vector2> tiles, Dictionary<Vector2, Tile> tilePositions, Vector2 chunkCoordinate)
    {
        _atlas = atlas;
        Tiles = tiles;
        TilePositions = tilePositions;
        ChunkCoordinate = chunkCoordinate;
        ChunkSize = chunkSize;
        Center = new Vector2(ChunkSize * 0.5f, ChunkSize * 0.5f);

        ChunkManager.ChunkLookup.Add(this, ChunkCoordinate);
        ChunkManager.PosLookup.Add(ChunkCoordinate, this);
    }

    public Chunk(TextureAtlas atlas, int chunkSize, Vector2 chunkCoordinate)
    {
        _atlas = atlas;
        ChunkSize = chunkSize;
        ChunkCoordinate = chunkCoordinate;
        Center = new Vector2(ChunkSize * 0.5f, ChunkSize * 0.5f);

        ChunkManager.ChunkLookup.Add(this, ChunkCoordinate);
        ChunkManager.PosLookup.Add(ChunkCoordinate, this);
    }

    public TileType GetTileType(Vector2 pos) => LocalTilePositions[pos].TileType;

    public void Generate(float[,] noiseMap, Vector2 origin)
    {
        Dictionary<Tile, Vector2> tiles = new Dictionary<Tile, Vector2>();
        Dictionary<Vector2, Tile> positions = new Dictionary<Vector2, Tile>();
        Dictionary<Vector2, Tile> localPositions = new Dictionary<Vector2, Tile>();

        for (int y = -Bounds + 1; y <= Bounds; y++)
        {
            for (int x = -Bounds + 1; x <= Bounds; x++)
            {
                Tile tile = new Tile(_atlas.GetTile("White"), new Vector2(x, y) + origin, EvaluateHeight(noiseMap[x + Bounds - 1, y + Bounds - 1]));
                tiles.Add(tile, tile.Position);
                positions.Add(tile.Position, tile);
                localPositions.Add(new Vector2(x, y), tile);
            }
        }

        Tiles = tiles;
        TilePositions = positions;
        LocalTilePositions = localPositions;
    }

    public void Regenerate(float[,] noiseMap, Vector2 origin, Vector2 newCoordinate)
    {
        Tile[] previousTiles = Tiles.Keys.ToArray();
        int i = 0;

        Dictionary<Tile, Vector2> tiles = new Dictionary<Tile, Vector2>();
        Dictionary<Vector2, Tile> positions = new Dictionary<Vector2, Tile>();

        for (int y = -Bounds + 1; y <= Bounds; y++)
        {
            for (int x = -Bounds + 1; x <= Bounds; x++)
            {
                previousTiles[i].SetTile(new Vector2(x, y) + origin, EvaluateHeight(noiseMap[x + Bounds - 1, y + Bounds - 1]));
                
                tiles.Add(previousTiles[i], new Vector2(x, y));
                positions.Add(new Vector2(x, y), previousTiles[i]);

                i++;
            }
        }

        Tiles = tiles;
        TilePositions = positions;
        ChunkCoordinate = newCoordinate;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach(Tile tile in Tiles.Keys)
        {
            tile.Draw(spriteBatch);
        }
    }

    private TileType EvaluateHeight(float value)
    {
        switch (value)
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
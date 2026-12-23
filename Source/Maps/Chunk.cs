using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;
using PracticeTwo.Managers;
using PracticeTwo.Data;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace PracticeTwo.Maps;

public class Chunk
{
    public int ChunkSize { get; private set; } = 128; 
    public Vector2 Center;
    public Vector2 ChunkCoordinate { get; }
    public Dictionary<Tile, Vector2> Tiles { get; private set; }
    public Dictionary<Vector2, Tile> TilePositions { get; private set; }

    public Chunk(int chunkSize, Dictionary<Tile, Vector2> tiles, Dictionary<Vector2, Tile> tilePositions, Vector2 chunkCoordinate)
    {
        Tiles = tiles;
        TilePositions = tilePositions;
        ChunkCoordinate = chunkCoordinate;
        ChunkSize = chunkSize;
        Center = new Vector2(ChunkSize * 0.5f, ChunkSize * 0.5f);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach(Tile tile in Tiles.Keys)
        {
            tile.Draw(spriteBatch);
        }
    }
}
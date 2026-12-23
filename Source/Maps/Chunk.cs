using Microsoft.Xna.Framework;
using PracticeTwo.Graphics;
using PracticeTwo.Managers;
using PracticeTwo.Data;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace PracticeTwo.Maps;

public class Chunk
{
    private const int CHUNK_SIZE = GameConstants.CHUNK_SIZE;
    public Vector2 Center = new Vector2(CHUNK_SIZE * 0.5f, CHUNK_SIZE * 0.5f);
    public Vector2 ChunkCoordinate { get; }
    public Dictionary<Tile, Vector2> Tiles { get; private set; }
    public Dictionary<Vector2, Tile> TilePositions { get; private set; }

    public Chunk(Dictionary<Tile, Vector2> tiles, Dictionary<Vector2, Tile> tilePositions, Vector2 chunkCoordinate)
    {
        Tiles = tiles;
        TilePositions = tilePositions;
        ChunkCoordinate = chunkCoordinate;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach(Tile tile in Tiles.Keys)
        {
            tile.Draw(spriteBatch);
        }
    }
}
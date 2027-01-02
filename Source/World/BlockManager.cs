using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;

namespace PracticeTwo.World;

public static class BlockManager
{
    public static Dictionary<Block, Vector2> BlockLookup = new();
    public static Dictionary<Vector2, Block> PosLookup = new();
    public static Dictionary<Vector2, Vector2[,]> BlocksByChunk = new();

    public static void Add(Block block)
    {
        Vector2 localPos = MapData.GetRelativePos(block.GlobalPosition);
        BlockLookup.Add(block, block.GlobalPosition);
        PosLookup.Add(block.GlobalPosition, block);
        if(!BlocksByChunk.ContainsKey(MapData.GetChunkCoordinate(block.GlobalPosition)))
            BlocksByChunk.Add(MapData.GetChunkCoordinate(block.GlobalPosition), new Vector2[MapData.ChunkSize, MapData.ChunkSize]);

        BlocksByChunk[MapData.GetChunkCoordinate(block.GlobalPosition)][(int)localPos.X, (int)localPos.Y] = localPos;
    }

    public static void ResetAll()
    {
        BlockLookup.Clear();
        PosLookup.Clear();
        BlocksByChunk.Clear();
    }

    public static void Draw(SpriteBatch spriteBatch)
    {
        
    }
}
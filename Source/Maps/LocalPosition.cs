using Microsoft.Xna.Framework;

namespace PracticeTwo.Maps;

public struct LocalPosition
{
    public Vector2 ChunkCoordinate { get; }
    public Vector2 TilePos { get; }

    public LocalPosition(Vector2 chunkCoordinate, Vector2 tilePos)
    {
        ChunkCoordinate = chunkCoordinate;
        TilePos = tilePos;
    }
}
using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace PracticeTwo.Data;

public static class MapData
{
    public static int ChunkSize { get; set; }
    public static int ChunkBounds => ChunkSize / 2;

    public static Vector2 GetRelativePos(Vector2 pos)
    {
        float x = pos.X - GetChunkAtPos(pos).X;
        float y = pos.Y - GetChunkAtPos(pos).Y;
        return new Vector2(Math.Clamp(x, -ChunkBounds + 1, ChunkBounds), Math.Clamp(y, -ChunkBounds + 1, ChunkBounds));
    }

    public static Vector2 GetChunkAtPos(Vector2 pos)
    {
        return GetChunkCoordinate(pos) * ChunkSize;
    }

    public static Vector2 GetChunkCoordinate(Vector2 pos)
    {
        Vector2 relativeRaw = new Vector2(pos.X / ChunkSize, pos.Y / ChunkSize);
        return new Vector2((float)Math.Round(relativeRaw.X), (float)Math.Round(relativeRaw.Y));
    }

    public static Vector2 GetGlobalPos(Vector2 chunkCoordinate, Vector2 localPos)
    {
        return chunkCoordinate * ChunkSize + localPos;
    }

}
using Microsoft.Xna.Framework;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System;
using System.Diagnostics;

namespace PracticeTwo.Maps;

public static class ChunkManager
{
    public static Chunk[] Chunks;
    public static Dictionary<Chunk, Vector2> ChunkLookup = new();
    public static Dictionary<Vector2, Chunk> PosLookup = new();
    public static Chunk CurrentChunk { get; private set; }
    public static Vector2 LastPlayerPosition { get; private set; }
    public static Vector2 RelativePlayerPosition { get; private set; }
    public static int Seed { get; private set; }
    public static float Scale { get; private set; }
    public static int NoiseType { get; private set; }

    private static bool _generated = false;

    public static void UpdateCurrentChunk(Chunk chunk, Player player)
    {
        CurrentChunk = chunk;
        RelativePlayerPosition = Vector2.Zero;
        LastPlayerPosition = player.Position / GameConstants.TILE_SIZE;
    }

    public static void Draw(SpriteBatch spriteBatch)
    {
        foreach (Chunk chunk in Chunks)
        {
            chunk.Draw(spriteBatch);
        }
    }

    public static void GenerateAllChunks(TextureAtlas atlas, int chunkSize, float scale, int seed, int noiseType, Vector2 origin, Player player)
    {
        PosLookup.Clear();
        ChunkLookup.Clear();
        Chunks = new Chunk[9];

        int i = 0;
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2 relativeOrigin = origin + new Vector2(x, y);
                Vector2 relativeaAdjustedOrigin = relativeOrigin * chunkSize;
                Chunks[i] = MapGenerator.GenerateChunk(atlas, chunkSize, scale, seed, relativeaAdjustedOrigin, relativeaAdjustedOrigin, relativeOrigin, noiseType);
                i++;
            }
        }

        CurrentChunk = PosLookup[Vector2.Zero];

        if (_generated)
        {
            Teleport(Vector2.Zero, player);
        }
        else _generated = true;
        
        player.SetNewPos(Vector2.Zero);
        LastPlayerPosition = player.Position / GameConstants.TILE_SIZE;
        RelativePlayerPosition = Vector2.Zero;

    }

    public static void UpdatePlayer(Player player)
    {
        Chunk newChunk = GetChunkInMoveDir(player.Position);
        RelativePlayerPosition = GetNewRelativePos(player.Position);

        if (CurrentChunk != newChunk)
        {
            RelativePlayerPosition = GetRelativePosInChunk(newChunk, player.Position);
            CurrentChunk = newChunk;
            Regenerate(newChunk.ChunkCoordinate, NoiseType);
        }

        LastPlayerPosition = player.Position / GameConstants.TILE_SIZE;
    }

    public static void SetGenInfo(int seed, float scale, int noiseType)
    {
        Seed = seed;
        Scale = scale;
        NoiseType = noiseType;
    }

    public static bool CanMove(Vector2 pos)
    {
        Chunk chunkToCheck = GetChunkInMoveDir(pos);
        Vector2 posToCheck = GetRelativePosInChunk(chunkToCheck, pos);

        if (chunkToCheck.GetTileType(posToCheck) == TileType.Water || chunkToCheck.GetTileType(posToCheck) == TileType.Ocean) return false;
        return true;
    }

    public static void Teleport(Vector2 pos, Player player)
    {
        Vector2 chunkCoords = GetChunkCoordinate(pos);
        Vector2 newCenter = GetChunkAtPos(pos);

        RelativePlayerPosition = GetRelativePos(pos);
        RegenerateAll(newCenter, chunkCoords);
        player.SetNewPos(pos);
        LastPlayerPosition = pos;
    }

    private static LocalPosition GetLocalPosition(Vector2 pos)
    {
        return new LocalPosition(GetChunkCoordinate(pos), GetRelativePos(pos));
    }

    private static Vector2 GetChunkCoordinate(Vector2 pos)
    {
        int chunkBounds = CurrentChunk.ChunkSize;
        Vector2 relativeRaw = new Vector2(pos.X / chunkBounds, pos.Y / chunkBounds);
        return new Vector2((float)Math.Round(relativeRaw.X), (float)Math.Round(relativeRaw.Y));
    }

    private static Vector2 GetChunkAtPos(Vector2 pos)
    {
        return GetChunkCoordinate(pos) * CurrentChunk.ChunkSize;
    }

    private static Vector2 GetRelativePos(Vector2 pos)
    {
        return pos - GetChunkAtPos(pos);
    }

    private static Chunk GetChunkInMoveDir(Vector2 pos)
    {
        int bounds = CurrentChunk.Bounds;
        Vector2 chunkDir = new Vector2(
            GetNewRelativePos(pos).X > bounds ? 1 : GetNewRelativePos(pos).X < -bounds + 1 ? -1 : 0,
            GetNewRelativePos(pos).Y > bounds ? 1 : GetNewRelativePos(pos).Y < -bounds + 1 ? -1 : 0
        );

        return PosLookup[CurrentChunk.ChunkCoordinate + chunkDir];
    }

    private static void UpdateChunkLookup(Vector2 oldCoord, Vector2 newCoord)
    {
        Chunk chunkToUpdate = PosLookup[oldCoord];
        ChunkLookup[chunkToUpdate] = newCoord;
        PosLookup.Remove(oldCoord);
        PosLookup.Add(newCoord, chunkToUpdate);
    }

    private static void UpdateChunkLookup(Vector2[] oldCoords, Vector2[] newCoords)
    {
        Chunk[] chunks = new Chunk[newCoords.Length];

        for (int i = 0; i < oldCoords.Length; i++)
        {
            chunks[i] = PosLookup[oldCoords[i]];
            PosLookup.Remove(ChunkLookup[chunks[i]]);
        }
        for (int i = 0; i < newCoords.Length; i++)
        {
            ChunkLookup[chunks[i]] = newCoords[i];
            PosLookup.Add(newCoords[i], chunks[i]);
        }
    }

    private static void RegenerateAll(Vector2 coords, Vector2 chunkCoord)
    {
        int i = 0;
        Vector2[] oldCoords = new Vector2[9];
        Vector2[] newCoords = new Vector2[9];

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2 newChunkCoord = chunkCoord + new Vector2(x, y);
                oldCoords[i] = Chunks[i].ChunkCoordinate;
                newCoords[i] = newChunkCoord;
                MapGenerator.RegenerateChunk(Chunks[i], coords + (new Vector2(x, y) * CurrentChunk.ChunkSize),
                Scale, Seed, coords + (new Vector2(x, y) * CurrentChunk.ChunkSize), newChunkCoord, NoiseType);

                if (newChunkCoord - chunkCoord == Vector2.Zero)
                {
                    CurrentChunk = Chunks[i];
                }
                i++;
            }
        }

        UpdateChunkLookup(oldCoords, newCoords);
    }

    private static void Regenerate(Vector2 coord, int noiseType)
    {
        Vector2[] allChunks = new Vector2[9];
        List<Vector2> coordsToReload = new();
        List<Chunk> chunksToReload = new();
        int i = 0;

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                allChunks[i] = coord + new Vector2(x, y);
                i++;
            }
        }

        foreach (Vector2 pos in allChunks)
        {
            bool doesExist = false;
            foreach (Chunk chunk in Chunks)
            {
                if (chunk.ChunkCoordinate == pos) doesExist = true;
            }

            if (!doesExist) coordsToReload.Add(pos);
        }

        foreach (Chunk chunk in Chunks)
        {
            bool doesExist = false;
            foreach (Vector2 pos in allChunks)
            {
                if (pos == chunk.ChunkCoordinate)
                {
                    doesExist = true;
                }
            }
            if (!doesExist)
            {
                chunksToReload.Add(chunk);
            }
        }

        for (i = 0; i < coordsToReload.Count; i++)
        {
            Vector2 origin = coordsToReload[i] * chunksToReload[i].ChunkSize;
            Vector2 oldCoord = chunksToReload[i].ChunkCoordinate;
            MapGenerator.RegenerateChunk(chunksToReload[i], origin, Scale, Seed, origin, coordsToReload[i], noiseType);

            UpdateChunkLookup(oldCoord, coordsToReload[i]);
        }
    }

    private static Vector2 GetRelativePosInChunk(Chunk chunk, Vector2 pos)
    {
        return (pos / GameConstants.TILE_SIZE) - (chunk.ChunkCoordinate * chunk.ChunkSize);
    }

    private static Vector2 GetNewRelativePos(Vector2 pos)
    {
        Vector2 position = pos / GameConstants.TILE_SIZE;
        Vector2 relativePos = RelativePlayerPosition;
        if (position.X > LastPlayerPosition.X) relativePos = new Vector2(relativePos.X + 1, relativePos.Y);
        else if (position.X < LastPlayerPosition.X) relativePos = new Vector2(relativePos.X - 1, relativePos.Y);
        if (position.Y > LastPlayerPosition.Y) relativePos = new Vector2(relativePos.X, relativePos.Y + 1);
        else if (position.Y < LastPlayerPosition.Y) relativePos = new Vector2(relativePos.X, relativePos.Y - 1);

        return relativePos;
    }

    private static Vector2 GetValidStartPos(Vector2 start)
    {
        Vector2 startPos = start;

        int bestFound = CurrentChunk.Bounds - 1;

        for(int x = -1; x <= 1; x++)
        {
            for(int y = -1; y <= 1; y++)
            {
                Vector2 posToCheck = GetClosestStartTile(new Vector2(x, y), bestFound);
                if(GetNumSteps(posToCheck) < bestFound)
                {
                    bestFound = GetNumSteps(posToCheck);
                    startPos = posToCheck;
                }
            } 
        }
        
        if(bestFound == CurrentChunk.Bounds - 1) startPos = new Vector2(CurrentChunk.Bounds - 1, CurrentChunk.Bounds - 1);
        return startPos;
    }

    private static Vector2 GetClosestStartTile(Vector2 direction, int limit)
    {
        Vector2 posToCheck = Vector2.Zero;
        int x = (int)direction.X;
        int y = (int)direction.Y;
        int i = 0;

        bool foundTile = false;
        while (!foundTile)
        {
            if (CanMove(posToCheck * GameConstants.TILE_SIZE))
                foundTile = true;

            else
            {
                posToCheck.X += x;
                posToCheck.Y += y;
                i++;
            }
            
            if(i >= limit) return new Vector2(CurrentChunk.Bounds + 1, CurrentChunk.Bounds + 1);
        }

        return posToCheck;
    }
    
    private static int GetNumSteps(Vector2 pos)
    {
        int i = 0;
        int posX = (int)pos.X;
        int posY = (int)pos.Y;
        while(posX != 0 && posY != 0)
        {
            if(posX != 0)
            {
                if(posX < 0) posX++;
                else posX--;
            }
            if(posY != 0)
            {
                if(posY < 0) posY++;
                else posY--;
            }

            i++;
        }
        return i;
    }

}
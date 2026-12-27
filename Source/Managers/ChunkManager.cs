using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System;

namespace PracticeTwo.Managers;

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
                Chunks[i] = GridManager.GenerateChunk(atlas, chunkSize, scale, seed, relativeaAdjustedOrigin, relativeaAdjustedOrigin, relativeOrigin, noiseType);
                i++;
            }
        }
        CurrentChunk = PosLookup[Vector2.Zero];

        if(_generated)
        {
            RegenerateAll(Vector2.Zero, Vector2.Zero);
            Teleport(Vector2.Zero, player);
            Debug.WriteLine("CHUNKM " + noiseType);
        }
        else _generated = true;

    }

    public static void UpdateChunk(Chunk chunk, int id)
    {
        Chunks[id] = chunk;
    }

    public static void UpdatePlayer(Player player)
    {
        Vector2 position = player.Position / GameConstants.TILE_SIZE;
        if (position.X > LastPlayerPosition.X) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X + 1, RelativePlayerPosition.Y);
        else if (position.X < LastPlayerPosition.X) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X - 1, RelativePlayerPosition.Y);
        if (position.Y > LastPlayerPosition.Y) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, RelativePlayerPosition.Y + 1);
        else if (position.Y < LastPlayerPosition.Y) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, RelativePlayerPosition.Y - 1);

        LastPlayerPosition = position;

        Chunk newChunk = CurrentChunk;
        Vector2 regenerateDir = Vector2.Zero;

        if (RelativePlayerPosition.X > CurrentChunk.Bounds && RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom right
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X + 1, CurrentChunk.ChunkCoordinate.Y + 1)];
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds + 1, -CurrentChunk.Bounds + 1);
            regenerateDir = Vector2.One;
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds + 1 && RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom left
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X - 1, CurrentChunk.ChunkCoordinate.Y + 1)];
            RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, -CurrentChunk.Bounds + 1);
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds + 1 && RelativePlayerPosition.Y < -CurrentChunk.Bounds + 1)
        {
            // Player moved to top left
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X - 1, CurrentChunk.ChunkCoordinate.Y - 1)];
            RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, CurrentChunk.Bounds);
        }
        else if (RelativePlayerPosition.X > CurrentChunk.Bounds && RelativePlayerPosition.Y < -CurrentChunk.Bounds + 1)
        {
            // Player moved to top right
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X + 1, CurrentChunk.ChunkCoordinate.Y - 1)];
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds + 1, CurrentChunk.Bounds);
        }

        else if (RelativePlayerPosition.X > CurrentChunk.Bounds)
        {
            // Player moved to right
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X + 1, CurrentChunk.ChunkCoordinate.Y)];
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds + 1, RelativePlayerPosition.Y);
        }
        else if (RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X, CurrentChunk.ChunkCoordinate.Y + 1)];
            RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, -CurrentChunk.Bounds + 1);
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds + 1)
        {
            // Player moved to left
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X - 1, CurrentChunk.ChunkCoordinate.Y)];
            RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, RelativePlayerPosition.Y);
        }
        else if (RelativePlayerPosition.Y < -CurrentChunk.Bounds + 1)
        {
            // Player moved to top
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X, CurrentChunk.ChunkCoordinate.Y - 1)];
            RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, CurrentChunk.Bounds);
        }

        if (CurrentChunk != newChunk)
        {
            CurrentChunk = newChunk;
            Regenerate(newChunk.ChunkCoordinate, NoiseType);
        }
    }

    public static void SetGenInfo(int seed, float scale, int noiseType)
    {
        Seed = seed;
        Scale = scale;
        NoiseType = noiseType;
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
        }
        for(int i = 0; i < newCoords.Length; i++)
        {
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
                GridManager.RegenerateChunk(Chunks[i], coords + (new Vector2(x, y) * CurrentChunk.ChunkSize), 
                Scale, Seed, coords + (new Vector2(x, y) * CurrentChunk.ChunkSize), newChunkCoord, NoiseType);

                if (newChunkCoord == Vector2.Zero)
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
            GridManager.RegenerateChunk(chunksToReload[i], origin, Scale, Seed, origin, coordsToReload[i], noiseType);

            UpdateChunkLookup(oldCoord, coordsToReload[i]);
        }
    }

    public static void Teleport(Vector2 pos, Player player)
    {
        int chunkBounds = CurrentChunk.ChunkSize;
        Vector2 relativeRaw = new Vector2(pos.X / chunkBounds, pos.Y / chunkBounds);
        Vector2 chunkCoords = new Vector2((float)Math.Round(relativeRaw.X), (float)Math.Round(relativeRaw.Y));
        Vector2 newCenter = chunkCoords * chunkBounds;
        Vector2 newRelativePos = pos - newCenter;

        player.SetNewPos(pos);
        RelativePlayerPosition = newRelativePos;
        Debug.WriteLine($"{RelativePlayerPosition} | {chunkCoords}");
        RegenerateAll(newCenter, chunkCoords);
    }

}
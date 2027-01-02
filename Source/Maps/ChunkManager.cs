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
    public static int Seed { get; private set; }
    public static float Scale { get; private set; }
    public static int NoiseType { get; private set; }

    public static void Draw(SpriteBatch spriteBatch, Rectangle drawRect)
    {
        foreach (Chunk chunk in Chunks)
        {
            chunk.Draw(spriteBatch, drawRect);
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
        LocalPosition startPos = FindValidStartTile();
        Teleport(MapData.GetGlobalPos(startPos.ChunkCoordinate, startPos.TilePos), player);
    }

    public static void SetGenInfo(int seed, float scale, int noiseType)
    {
        Seed = seed;
        Scale = scale;
        NoiseType = noiseType;
    }

    public static bool IsValidTile(Vector2 pos)
    {
        if(PosLookup.ContainsKey(MapData.GetChunkCoordinate(pos)))
        {
            TileType type = PosLookup[MapData.GetChunkCoordinate(pos)].GetTileType(MapData.GetRelativePos(pos));
            return type != TileType.Ocean && type != TileType.Water;
        }

        return false;
    }

    public static void UpdatePlayer(Player player)
    {
        Chunk previousChunk = CurrentChunk;
        CurrentChunk = PosLookup[MapData.GetChunkCoordinate(player.Position / GameConstants.TILE_SIZE)];
        if(CurrentChunk != previousChunk)
        {
            RegenerateChunks(MapData.GetChunkAtPos(player.Position / GameConstants.TILE_SIZE), CurrentChunk.ChunkCoordinate);
            Debug.WriteLine("REGENERATE!");
            // Why does it happen twice
        }
    }

    public static void Teleport(Vector2 pos, Player player)
    {
        Vector2 chunkCoords = MapData.GetChunkCoordinate(pos);
        Vector2 newCenter = MapData.GetChunkAtPos(pos);

        RegenerateChunks(newCenter, chunkCoords);
        player.SetNewPos(pos);
        UpdatePlayer(player);
    }

    public static LocalPosition FindValidStartTile()
    {
        Vector2 startTile = Vector2.Zero;
        int currentBest = int.MaxValue;
        Vector2 bestChunk = Vector2.Zero;

        foreach(Chunk chunk in Chunks)
        {
            foreach(Vector2 pos in chunk.LocalTilePositions.Keys)
            {
                TileType type = chunk.GetTileType(pos);
                if (type != TileType.Water && type != TileType.Ocean)
                {
                    Vector2 absPos = new Vector2(Math.Abs(pos.X), Math.Abs(pos.Y));
                    int chunkSteps = (int)Math.Max(Math.Abs(chunk.ChunkCoordinate.X), Math.Abs(chunk.ChunkCoordinate.Y));
                    int maxSteps = (int)Math.Max(absPos.X + (chunkSteps * chunk.Bounds), absPos.Y + (chunkSteps * chunk.Bounds));
                    if(maxSteps < currentBest)
                    {
                        bestChunk = chunk.ChunkCoordinate;
                        currentBest = maxSteps;
                        startTile = pos;
                    }
                }
            }
        }

        return new LocalPosition(bestChunk, startTile);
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

    private static void RegenerateChunks(Vector2 chunkLocation, Vector2 chunkCoord)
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
                MapGenerator.RegenerateChunk(Chunks[i], chunkLocation + (new Vector2(x, y) * CurrentChunk.ChunkSize),
                Scale, Seed, chunkLocation + (new Vector2(x, y) * CurrentChunk.ChunkSize), newChunkCoord, NoiseType);

                if (newChunkCoord - chunkCoord == Vector2.Zero)
                {
                    CurrentChunk = Chunks[i];
                }
                i++;
            }
        }

        UpdateChunkLookup(oldCoords, newCoords);
    }
}
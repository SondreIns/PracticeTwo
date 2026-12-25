using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

namespace PracticeTwo.Managers;

public static class ChunkManager
{
    public static Chunk[] Chunks = new Chunk[9];
    public static Dictionary<Chunk, Vector2> ChunkLookup = new();
    public static Dictionary<Vector2, Chunk> PosLookup = new();
    public static Chunk CurrentChunk { get; private set; }
    public static Vector2 LastPlayerPosition { get; private set; }
    public static Vector2 RelativePlayerPosition { get; private set; }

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

    public static void UpdateChunk(Chunk chunk, int id)
    {
        Chunks[id] = chunk;
    }

    public static void UpdatePlayer(Player player)
    {
        Vector2 position = player.Position / GameConstants.TILE_SIZE;
        if(position.X > LastPlayerPosition.X) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X + 1, RelativePlayerPosition.Y);
        else if (position.X < LastPlayerPosition.X) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X - 1, RelativePlayerPosition.Y);
        if (position.Y > LastPlayerPosition.Y) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, RelativePlayerPosition.Y + 1);
        else if (position.Y < LastPlayerPosition.Y) RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, RelativePlayerPosition.Y - 1);

        LastPlayerPosition = position;

        Chunk newChunk = CurrentChunk;

        if (RelativePlayerPosition.X > CurrentChunk.Bounds && RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom right
            newChunk = Chunks.First(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y > CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, -CurrentChunk.Bounds);
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds && RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom left
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X - 1, CurrentChunk.ChunkCoordinate.Y + 1)];
            RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, -CurrentChunk.Bounds);
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds && RelativePlayerPosition.Y < -CurrentChunk.Bounds)
        {
            // Player moved to top left
            newChunk = Chunks.First(c => c.ChunkCoordinate.X < -CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y < -CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, CurrentChunk.Bounds);
        }
        else if (RelativePlayerPosition.X > CurrentChunk.Bounds && RelativePlayerPosition.Y < -CurrentChunk.Bounds)
        {
            // Player moved to top right
            newChunk = Chunks.First(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y < -CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, CurrentChunk.Bounds);
        }

        else if (RelativePlayerPosition.X > CurrentChunk.Bounds)
        {
            // Player moved to right
            newChunk = Chunks.First(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y == CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, RelativePlayerPosition.Y);
        }
        else if (RelativePlayerPosition.Y > CurrentChunk.Bounds)
        {
            // Player moved to bottom
            newChunk = Chunks.First(c => c.ChunkCoordinate.X == CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y > CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, -CurrentChunk.Bounds);
        }
        else if (RelativePlayerPosition.X < -CurrentChunk.Bounds)
        {
            // Player moved to left
            newChunk = Chunks.First(c => c.ChunkCoordinate.X < -CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y == CurrentChunk.ChunkCoordinate.Y);
            RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, RelativePlayerPosition.Y);
        }
        else if (RelativePlayerPosition.Y < -CurrentChunk.Bounds)
        {
            // Player moved to top
            newChunk = PosLookup[new Vector2(CurrentChunk.ChunkCoordinate.X, CurrentChunk.ChunkCoordinate.Y - 1)];
            RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, CurrentChunk.Bounds);
        }

        if (CurrentChunk != newChunk)
        {
            Debug.WriteLine($"MOVED CHUNK FROM {CurrentChunk.ChunkCoordinate} TO  {newChunk.ChunkCoordinate}");
            CurrentChunk = newChunk;
        }
    }

}
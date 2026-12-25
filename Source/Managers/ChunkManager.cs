using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using System.Diagnostics;

namespace PracticeTwo.Managers;

public static class ChunkManager
{
    public static Chunk[] Chunks = new Chunk[9];
    public static Chunk CurrentChunk { get; private set; }
    public static Vector2 LastPlayerPosition { get; private set; }
    public static Vector2 RelativePlayerPosition { get; private set; }

    public static void UpdateCurrentChunk(Chunk chunk, Player player)
    {
        CurrentChunk = chunk;
        RelativePlayerPosition = player.Position / GameConstants.TILE_SIZE;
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
        if (position != LastPlayerPosition)
        {
            Chunk newChunk = CurrentChunk;

            if (position.X > CurrentChunk.Bounds && position.Y > CurrentChunk.Bounds)
            {
                // Player moved to bottom right
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y > CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, -CurrentChunk.Bounds);
            }
            else if (position.X < -CurrentChunk.Bounds && position.Y > CurrentChunk.Bounds)
            {
                // Player moved to bottom left
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X < -CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y > CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, -CurrentChunk.Bounds);
            }
            else if (position.X < -CurrentChunk.Bounds && position.Y < -CurrentChunk.Bounds)
            {
                // Player moved to top left
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X < -CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y < -CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(CurrentChunk.Bounds, CurrentChunk.Bounds);
            }
            else if (position.X > CurrentChunk.Bounds && position.Y < -CurrentChunk.Bounds)
            {
                // Player moved to top right
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y < -CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, CurrentChunk.Bounds);
            }

            else if (position.X > CurrentChunk.Bounds)
            {
                // Player moved to right
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X > CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y == CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, RelativePlayerPosition.Y);
            }
            else if (position.Y > CurrentChunk.Bounds)
            {
                // Player moved to bottom
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X == CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y > CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, -CurrentChunk.Bounds);
            }
            else if (position.X < -CurrentChunk.Bounds)
            {
                // Player moved to left
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X < -CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y == CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(-CurrentChunk.Bounds, RelativePlayerPosition.Y);
            }
            else if (position.Y < -CurrentChunk.Bounds)
            {
                // Player moved to top
                newChunk = Chunks.FirstOrDefault(c => c.ChunkCoordinate.X == CurrentChunk.ChunkCoordinate.X && c.ChunkCoordinate.Y < -CurrentChunk.ChunkCoordinate.Y);
                LastPlayerPosition = player.Position;
                RelativePlayerPosition = new Vector2(RelativePlayerPosition.X, CurrentChunk.Bounds);
            }

            if (CurrentChunk != newChunk)
            {

                Debug.WriteLine($"MOVED CHUNK FROM {CurrentChunk.ChunkCoordinate} TO  {newChunk.ChunkCoordinate}");
            }
        }
    }

}
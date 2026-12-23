using Microsoft.Xna.Framework;
using PracticeTwo.Maps;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using Microsoft.Xna.Framework.Graphics;

namespace PracticeTwo.Managers;

public static class ChunkManager
{
    public static Chunk[] Chunks = new Chunk[9];

    public static void Draw(SpriteBatch spriteBatch)
    {
        foreach(Chunk chunk in Chunks)
        {
            chunk.Draw(spriteBatch);
        }
    }

    public static void UpdateChunk(Chunk chunk, int id)
    {
        Chunks[id] = chunk;
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;
using PracticeTwo.Graphics;

namespace PracticeTwo.Maps;

public class Map
{
    public Vector2[] TilePositions { get; private set; }
    public Sprite[] Tiles { get; private set; }
    public List<Vector2> Walkable { get; private set; } = new();
    public List<Vector2> Obstacle { get; private set; } = new();

    private readonly TextureAtlas _atlas;

    public Map(TextureAtlas atlas)
    {
        _atlas = atlas;
    }

    public void GenerateMap(string[] mapData, Vector2 origin)
    {
        Random rand = new Random();
        List<Sprite> tiles = new();
        List<Vector2> positions = new();
        for(int y = 0; y < mapData.Length; y++)
        {
            for(int x = 0; x < mapData[y].Length; x++)
            {
                Sprite sprite;
                Vector2 pos = new Vector2(origin.X + x, origin.Y + y);
                if(mapData[y][x].Equals('0'))
                {
                    string spriteCol = rand.Next(0, 21) > 0 ? "LightYellow" : "DarkYellow"; 
                    sprite = _atlas.GetTile(spriteCol);
                    Walkable.Add(pos);
                }
                else
                {
                    sprite = _atlas.GetTile("Black");
                    Obstacle.Add(pos);
                }

                tiles.Add(sprite);
                positions.Add(pos);
            }
        }

        Tiles = tiles.ToArray();
        TilePositions = positions.ToArray();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for(int i = 0; i < TilePositions.Length; i++)
        {
            Tiles[i].Draw(spriteBatch, TilePositions[i] * GameConstants.TILE_SIZE);
        }
    }
}
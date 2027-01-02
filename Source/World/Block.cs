using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using PracticeTwo.Maps;

namespace PracticeTwo.World;

public class Block
{
    public LocalPosition LocalPosition { get; }
    public Vector2 GlobalPosition { get; }
    public bool Breakable { get; } = true;
    public int Health { get; protected set; }
    
    protected Sprite _sprite;

    public Block(Vector2 chunkID, Vector2 position, bool breakable, int hp, Sprite sprite)
    {
        LocalPosition = new LocalPosition(chunkID, MapData.GetRelativePos(position));
        GlobalPosition = position;
        Breakable = breakable;
        Health = hp;
        _sprite = sprite;
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, GlobalPosition);
    }
}
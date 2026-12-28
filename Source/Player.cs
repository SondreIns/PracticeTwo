using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Graphics;
using PracticeTwo.Data;
using PracticeTwo.Maps;
using System;
using System.Diagnostics;


public class Player
{
    private Sprite _sprite;
    private Vector2 _position;
    private TimeSpan _inputDelay = TimeSpan.FromMilliseconds(200);
    private TimeSpan _inputDelayCounter;

    public Vector2 Position => _position * GameConstants.TILE_SIZE;

    public Player(Sprite sprite)
    {
        _sprite = sprite;
        _position = new Vector2(0, 0);
    }

    public void Update(GameTime gameTime)
    {
        if(_inputDelayCounter >= _inputDelay && InputDirection() != Vector2.Zero)
        {
            Vector2 targetPos = _position + InputDirection();
            //bool debug = ChunkManager.CanMove(_position + InputDirection());
            //Debug.WriteLine(debug);
                _position = targetPos;
            _inputDelayCounter = TimeSpan.Zero;
            ChunkManager.UpdatePlayer(this);
        }

        _inputDelayCounter += gameTime.ElapsedGameTime;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position);
    }

    public void SetNewPos(Vector2 pos) => _position = pos;

    private Vector2 InputDirection()
    {
        KeyboardState keyBoard = Keyboard.GetState();
        
        Vector2 dir = Vector2.Zero;

        if (keyBoard.IsKeyDown(Keys.NumPad1)) dir =  new Vector2(-1, 1);
        if (keyBoard.IsKeyDown(Keys.NumPad2)) dir =  new Vector2(0, 1);
        if (keyBoard.IsKeyDown(Keys.NumPad3)) dir =  new Vector2(1, 1);
        if (keyBoard.IsKeyDown(Keys.NumPad4)) dir =  new Vector2(-1, 0);

        if (keyBoard.IsKeyDown(Keys.NumPad6)) dir =  new Vector2(1, 0);
        if (keyBoard.IsKeyDown(Keys.NumPad7)) dir =  new Vector2(-1, -1);
        if (keyBoard.IsKeyDown(Keys.NumPad8)) dir =  new Vector2(0, -1);
        if (keyBoard.IsKeyDown(Keys.NumPad9)) dir =  new Vector2(1, -1);

        return dir;
    }
}
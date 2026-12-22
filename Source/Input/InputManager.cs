using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace PracticeTwo.Input;

public static class InputManager
{
    public static KeyboardInfo Keyboard { get; private set; } = new KeyboardInfo();

    public static void Update(GameTime gameTime)
    {
        Keyboard.Update();
    }

    
}
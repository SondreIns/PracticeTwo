using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Input;
using PracticeTwo.Managers;


namespace PracticeTwo.UI;

public static class DebugUi
{
    public static bool MapGenUi = false;

    // Map Gen
    public static int Width = 256;
    public static int Height = 256;
    public static float Scale = 0.5f;
    public static int Seed = 1234;

    public static void Update(GameTime gameTime)
    {
        if(InputManager.Keyboard.WasKeyJustPressed(Keys.T))
        {
            MapGenUi = !MapGenUi;
        }
    }

    public static void Draw(GameTime gameTime)
    {
        DrawMapGenUi();
    }

    private static void DrawMapGenUi()
    {
        if(!MapGenUi) return;

        ImGui.Begin("MAP_GENERATOR");
        ImGui.InputInt("Width", ref Width);
        ImGui.InputInt("Height", ref Height);
        ImGui.InputFloat("SCALE", ref Scale);
        ImGui.InputInt("Seed", ref Seed);
        if (ImGui.Button("Generate new map")) GridManager.GenerateRandomMapTwo(Width, Height, Scale, Seed);
        ImGui.End();
    }
}
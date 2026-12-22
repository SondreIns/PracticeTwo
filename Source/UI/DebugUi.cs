using System;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Input;
using PracticeTwo.Managers;


namespace PracticeTwo.UI;

public static class DebugUi
{
    public static bool Overview = false;
    public static bool MapGenUi = false;
    public static bool Performance = false;


    // Map Gen
    public static int Width = 256;
    public static int Height = 256;
    public static float Scale = 0.5f;
    public static int Seed = 1234;

    public static void Update(GameTime gameTime)
    {
        if(InputManager.Keyboard.WasKeyJustPressed(Keys.T))
        {
            Overview = !Overview;
        }
    }

    public static void Draw(GameTime gameTime)
    {
        DrawOverviewWindow();
        DrawMapGenUi();
        DrawPerformanceWindow(gameTime);
    }

    private static void DrawMapGenUi()
    {
        if (!MapGenUi || !Overview) return;

        ImGui.Begin("MAP_GENERATOR");
        ImGui.InputInt("Width", ref Width);
        ImGui.InputInt("Height", ref Height);
        ImGui.InputFloat("SCALE", ref Scale);
        ImGui.InputInt("Seed", ref Seed);
        if (ImGui.Button("Generate new map")) GridManager.GenerateRandomMapTwo(Width, Height, Scale, Seed);
        ImGui.End();
    }

    private static void DrawPerformanceWindow(GameTime gameTime)
    {
        if (!Performance || !Overview) return;
        float fps = (float)Math.Round(1.0f / (float)gameTime.ElapsedGameTime.TotalSeconds, 4);
        ImGui.Begin("PERFORMANCE");
        ImGui.Text("FPS: " + fps);
        ImGui.End();
    }

    private static void DrawOverviewWindow()
    {
        if (!Overview) return;

        ImGui.Begin("DEBUG_UI");
        ImGui.Checkbox("PERFORMANCE", ref Performance);
        ImGui.Checkbox("MAP GENERATOR", ref MapGenUi);
        ImGui.End();
    }
}
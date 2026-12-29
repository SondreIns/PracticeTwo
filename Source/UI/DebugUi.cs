using System;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PracticeTwo.Data;
using PracticeTwo.Graphics;
using PracticeTwo.Input;
using PracticeTwo.Maps;


namespace PracticeTwo.UI;

public static class DebugUi
{
    // Debug windows start state
    public static bool Overview = false;
    public static bool MapGenUi = false;
    public static bool Performance = false;
    public static bool PlayerDebug = false;
    
    public static Player Player;

    // Map Gen
    public static int ChunkSize = 32;
    public static float Scale = 0.01f;
    public static int Seed = 1234;
    public static int NoiseType = 0;
    public static string[] NoiseTypes = ["Simplex2", "Simplex2S", "Perlin"];
    public static int PlayerX = 0;
    public static int PlayerY = 0;

    public static void Update()
    {
        if(InputManager.Keyboard.WasKeyJustPressed(Keys.T))
        {
            Overview = !Overview;
        }
    }

    public static void Draw(GameTime gameTime, TextureAtlas atlas)
    {
        DrawOverviewWindow();
        DrawMapGenUi(atlas);
        DrawPerformanceWindow(gameTime);
        DrawPlayerDebug();
    }

    public static void SetPlayer(Player player)
    {
        Player = player;
        PlayerX = (int)Player.Position.X / GameConstants.TILE_SIZE;
        PlayerY = (int)Player.Position.Y / GameConstants.TILE_SIZE;
    }

    private static void DrawMapGenUi(TextureAtlas atlas)
    {
        if (!MapGenUi) return;

        ImGui.Begin("MAP_GENERATOR");
        ImGui.InputInt("CHUNK SIZE", ref ChunkSize);
        ImGui.SliderFloat("SCALE", ref Scale, 0.001f, 0.1f);
        ImGui.InputInt("SEED", ref Seed);

        if(ImGui.BeginCombo("NOISE TYPE", NoiseTypes[NoiseType]))
        {
            for(int i = 0; i < NoiseTypes.Length; i++)
            {
                bool isSelected = NoiseTypes[NoiseType] == NoiseTypes[i];
                if(ImGui.Selectable(NoiseTypes[i], isSelected)) NoiseType = i;

                if(isSelected) ImGui.SetItemDefaultFocus();
            }
            ImGui.EndCombo();
        }

        if (ImGui.Button("GENERATE"))
        {
            ChunkManager.SetGenInfo(Seed, Scale, NoiseType);
            ChunkManager.GenerateAllChunks(atlas, ChunkSize, Scale, Seed, NoiseType, Vector2.Zero, Player);
        }
        ImGui.End();
    }

    private static void DrawPerformanceWindow(GameTime gameTime)
    {
        if (!Performance) return;
        float fps = (float)Math.Round(1.0f / (float)gameTime.ElapsedGameTime.TotalSeconds, 3);
        ImGui.Begin("PERFORMANCE");
        ImGui.Text("FPS: " + fps);
        ImGui.End();
    }

    private static void DrawOverviewWindow()
    {
        if (!Overview) return;

        ImGui.Begin("DEBUG_UI");
        ImGui.Checkbox("PLAYER DEBUG", ref PlayerDebug);
        ImGui.Checkbox("PERFORMANCE", ref Performance);
        ImGui.Checkbox("MAP GENERATOR", ref MapGenUi);
        ImGui.End();
    }

    private static void DrawPlayerDebug()
    {
        if(!PlayerDebug) return;

        ImGui.Begin("PLAYER_DEBUG");
        ImGui.Text($"POS: {Player.Position / GameConstants.TILE_SIZE}");
        ImGui.Text($"CHUNKPOS: {ChunkManager.GetRelativePos(Player.Position / GameConstants.TILE_SIZE)}");
        ImGui.Text($"CHUNKCOORD: {ChunkManager.CurrentChunk.ChunkCoordinate}");
        ImGui.NewLine();
        ImGui.InputInt("X", ref PlayerX);
        ImGui.InputInt("Y", ref PlayerY);
        if (ImGui.Button("TELEPORT")) ChunkManager.Teleport(new Vector2(PlayerX, PlayerY), Player);

        ImGui.End();
    }
}
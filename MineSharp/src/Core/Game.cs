namespace MineSharp.Core;

using OpenTK;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using MineSharp.World;
using MineSharp.Player;
using MineSharp.Rendering;
using MineSharp.UI;

class Game
{
    private World world = null!;
    private Player player = null!;

    public int Width { get; } = 1280;
    public int Height { get; } = 720;

    public void Run()
    {
        world = new World(seed: 42);
        player = new Player(world);

        var settings = new GameWindowSettings
        {
            RenderFrequency = 60,
            UpdateFrequency = 60,
        };
        var nativeSettings = new NativeWindowSettings
        {
            Size = new OpenTK.Mathematics.Vector2i(Width, Height),
            Title = "MineSharp",
        };

        using var window = new Rendering.GameWindow(settings, nativeSettings);
        window.Load += () => OnLoad(window);
        window.UpdateFrame += e => OnUpdate((float)e.Time, window);
        window.RenderFrame += e => OnRender((float)e.Time, window);

        world.GenerateSpawnArea(player);
        window.Run();
    }

    private void OnLoad(Rendering.GameWindow window)
    {
        Renderer.Init();
        Renderer.Resize(Width, Height);
    }

    private void OnUpdate(float dt, Rendering.GameWindow window)
    {
        var kb = window.KeyboardState;
        var ms = window.MouseState;
        player.Update(dt, kb, ms);
        world.Update(player.Position);
    }

    private void OnRender(float dt, Rendering.GameWindow window)
    {
        Renderer.Clear();

        float aspect = (float)window.Size.X / window.Size.Y;
        Renderer.SetProjectionPerspective(70f, aspect, 0.1f, 1000f);

        var view = OpenTK.Mathematics.Matrix4.LookAt(
            player.EyePosition,
            player.EyePosition + player.GetLookDirection(),
            OpenTK.Mathematics.Vector3.UnitY);
        Renderer.SetView(view);

        world.Render();
        HUD.Render(window.Size.X, window.Size.Y);

        window.Context.SwapBuffers();
    }
}

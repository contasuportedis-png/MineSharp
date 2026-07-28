namespace MineSharp.Rendering;

using OpenTK;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

public class GameWindow : OpenTK.Windowing.Desktop.GameWindow
{
    public GameWindow(GameWindowSettings gameSettings, NativeWindowSettings nativeSettings)
        : base(gameSettings, nativeSettings)
    {
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        CenterWindow();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        Renderer.Resize(e.Width, e.Height);
    }
}

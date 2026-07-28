namespace MineSharp.UI;

using OpenTK.Graphics.OpenGL;

public static class HUD
{
    public static void Render(int width, int height)
    {
        // ponytail: real text rendering needs a font atlas library
        // add when rendering text with StbImageSharp / font texture

        DrawCrosshair(width, height);
    }

    private static void DrawCrosshair(int width, int height)
    {
        float cx = width / 2f;
        float cy = height / 2f;
        float size = 10f;

        GL.Disable(EnableCap.DepthTest);
        GL.Color3(1f, 1f, 1f);
        GL.Begin(PrimitiveType.Lines);
        GL.Vertex2(cx - size, cy);
        GL.Vertex2(cx + size, cy);
        GL.Vertex2(cx, cy - size);
        GL.Vertex2(cx, cy + size);
        GL.End();
        GL.Enable(EnableCap.DepthTest);
    }
}

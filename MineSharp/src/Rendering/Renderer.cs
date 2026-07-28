namespace MineSharp.Rendering;

using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

public static class Renderer
{
    private static int shaderProgram;
    private static int viewMatrixLoc;
    private static int projectionMatrixLoc;
    private static int textureLoc;

    public static void Init()
    {
        GL.ClearColor(0.5f, 0.7f, 1.0f, 1.0f);
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.CullFace);
        GL.CullFace(CullFaceMode.Back);

        shaderProgram = CreateShader(VertexShaderSource, FragmentShaderSource);
        GL.UseProgram(shaderProgram);

        viewMatrixLoc = GL.GetUniformLocation(shaderProgram, "view");
        projectionMatrixLoc = GL.GetUniformLocation(shaderProgram, "projection");
        textureLoc = GL.GetUniformLocation(shaderProgram, "texture0");

        GL.Uniform1(textureLoc, 0);
    }

    public static void Resize(int width, int height)
    {
        GL.Viewport(0, 0, width, height);
    }

    public static void Clear()
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }

    public static void SetView(Matrix4 view)
    {
        GL.UseProgram(shaderProgram);
        GL.UniformMatrix4(viewMatrixLoc, false, ref view);
    }

    public static void SetProjection(Matrix4 proj)
    {
        GL.UseProgram(shaderProgram);
        GL.UniformMatrix4(projectionMatrixLoc, false, ref proj);
    }

    public static void SetProjectionPerspective(float fov, float aspect, float near, float far)
    {
        var proj = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(fov), aspect, near, far);
        SetProjection(proj);
    }

    private static int CreateShader(string vertex, string fragment)
    {
        int vs = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vs, vertex);
        GL.CompileShader(vs);

        int fs = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fs, fragment);
        GL.CompileShader(fs);

        int program = GL.CreateProgram();
        GL.AttachShader(program, vs);
        GL.AttachShader(program, fs);
        GL.LinkProgram(program);

        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        return program;
    }

    private const string VertexShaderSource = @"
#version 330 core
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aUV;

uniform mat4 view;
uniform mat4 projection;

out vec2 UV;
out float Light;

void main() {
    gl_Position = projection * view * vec4(aPos, 1.0);
    UV = aUV;
    vec3 norm = normalize(aNormal);
    Light = max(dot(norm, normalize(vec3(0.5, 1.0, 0.3))), 0.3);
}
";

    private const string FragmentShaderSource = @"
#version 330 core
in vec2 UV;
in float Light;

uniform sampler2D texture0;

out vec4 FragColor;

void main() {
    vec4 texColor = texture(texture0, UV);
    FragColor = vec4(texColor.rgb * Light, texColor.a);
}
";
}

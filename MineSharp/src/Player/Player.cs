namespace MineSharp.Player;

using OpenTK.Mathematics;
using OpenTK.Windowing.Common.Input;
using MineSharp.World;
using MineSharp.Utils;
using MineSharp.Blocks;

class Player
{
    private readonly World world;
    private readonly PlayerController controller;

    public Vector3 Position { get; set; }
    public Vector3 Velocity;
    public float Yaw { get; set; }
    public float Pitch { get; set; }
    public bool OnGround;

    private const float EyeHeight = 1.62f;
    private const float PlayerWidth = 0.6f;
    private const float PlayerHeight = 1.8f;
    private const float Gravity = 28f;
    private const float JumpSpeed = 8.5f;
    private const float MoveSpeed = 4.3f;

    public Inventory Inventory { get; } = new();
    public int SelectedSlot { get; set; }

    public Vector3 EyePosition => new(Position.X, Position.Y + EyeHeight, Position.Z);

    public Player(World world)
    {
        this.world = world;
        controller = new PlayerController(this, world);
    }

    public void SetSpawn(Vector3 pos)
    {
        Position = pos;
        Velocity = Vector3.Zero;
    }

    public void Update(float dt, KeyboardState kb, MouseState ms)
    {
        controller.Update(dt, kb, ms);
    }

    public void Render()
    {
        // First-person: no body rendered, only hand item (Future)
    }

    public Vector3i GetTargetBlock(float maxDistance = 5f)
    {
        return Raycast.Cast(world, EyePosition, GetLookDirection(), maxDistance);
    }

    public Vector3 GetLookDirection()
    {
        float cy = MathF.Cos(Yaw);
        return new Vector3(
            -MathF.Sin(Yaw) * MathF.Cos(Pitch),
            MathF.Sin(Pitch),
            -MathF.Cos(Yaw) * MathF.Cos(Pitch)
        ).Normalized();
    }
}

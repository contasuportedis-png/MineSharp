namespace MineSharp.Player;

using OpenTK;
using OpenTK.Mathematics;
using MineSharp.World;
using MineSharp.Blocks;
using MineSharp.Utils;
using OpenTK.Windowing.Common.Input;

public class PlayerController
{
    private readonly Player player;
    private readonly World world;
    private readonly InputManager input;

    private const float PlayerWidth = 0.6f;
    private const float PlayerHeight = 1.8f;
    private const float EyeHeight = 1.62f;
    private const float MoveSpeed = 4.3f;
    private const float SprintSpeed = 6.0f;
    private const float JumpForce = 8.5f;
    private const float Gravity = 28f;
    private const float Reach = 5f;

    private float mouseSensitivity = 0.15f;

    public PlayerController(Player player, World world)
    {
        this.player = player;
        this.world = world;
        this.input = new InputManager();
    }

    public void Update(float dt, KeyboardState kb, MouseState ms)
    {
        input.Update(kb, ms);
        UpdateRotation();
        UpdateMovement(dt);
        HandleBlockInteraction();
    }

    private void UpdateRotation()
    {
        float dx = input.MouseDeltaX * mouseSensitivity * 0.01f;
        float dy = input.MouseDeltaY * mouseSensitivity * 0.01f;

        player.Yaw -= dx;
        player.Pitch -= dy;
        player.Pitch = Math.Clamp(player.Pitch, -MathF.PI / 2 + 0.01f, MathF.PI / 2 - 0.01f);
    }

    private void UpdateMovement(float dt)
    {
        var vel = Vector3.Zero;
        float speed = input.Sprinting ? SprintSpeed : MoveSpeed;

        Vector3 forward = new(
            -MathF.Sin(player.Yaw),
            0,
            -MathF.Cos(player.Yaw)
        );
        Vector3 right = new(
            MathF.Cos(player.Yaw),
            0,
            -MathF.Sin(player.Yaw)
        );

        if (input.Forward) vel += forward * speed;
        if (input.Backward) vel -= forward * speed;
        if (input.Right) vel += right * speed;
        if (input.Left) vel -= right * speed;

        vel.Y = player.Velocity.Y - Gravity * dt;

        if (input.Jump && player.OnGround)
        {
            vel.Y = JumpForce;
            player.OnGround = false;
        }

        player.Velocity = new Vector3(vel.X, vel.Y, vel.Z);

        MoveWithCollision(vel * dt);

        if (input.SlotChanged >= 0 && input.SlotChanged < 9)
            player.SelectedSlot = input.SlotChanged;
    }

    private void MoveWithCollision(Vector3 delta)
    {
        var pos = player.Position;
        var min = new Vector3(pos.X - PlayerWidth / 2, pos.Y, pos.Z - PlayerWidth / 2);
        var max = new Vector3(pos.X + PlayerWidth / 2, pos.Y + PlayerHeight, pos.Z + PlayerWidth / 2);

        // X axis
        pos.X += delta.X;
        if (CheckCollision(pos))
        {
            pos.X -= delta.X;
        }

        // Z axis
        pos.Z += delta.Z;
        if (CheckCollision(pos))
        {
            pos.Z -= delta.Z;
        }

        // Y axis
        pos.Y += delta.Y;
        bool grounded = false;
        if (CheckCollision(pos))
        {
            if (delta.Y < 0)
            {
                grounded = true;
            }
            pos.Y -= delta.Y;
            player.Velocity = new Vector3(player.Velocity.X, 0, player.Velocity.Z);
        }
        player.OnGround = grounded;

        player.Position = pos;
    }

    private bool CheckCollision(Vector3 pos)
    {
        float w = PlayerWidth / 2f;
        float h = PlayerHeight;

        int minX = (int)Math.Floor(pos.X - w);
        int maxX = (int)Math.Floor(pos.X + w);
        int minY = (int)Math.Floor(pos.Y);
        int maxY = (int)Math.Floor(pos.Y + h);
        int minZ = (int)Math.Floor(pos.Z - w);
        int maxZ = (int)Math.Floor(pos.Z + w);

        for (int x = minX; x <= maxX; x++)
        for (int y = minY; y <= maxY; y++)
        for (int z = minZ; z <= maxZ; z++)
        {
            if (world.IsSolid(x, y, z)) return true;
        }

        return false;
    }

    private void HandleBlockInteraction()
    {
        if (input.BreakBlock)
        {
            var target = player.GetTargetBlock(Reach);
            if (target.Hit)
                world.SetBlock(target.X, target.Y, target.Z, BlockType.Air);
        }

        if (input.PlaceBlock)
        {
            var target = player.GetTargetBlock(Reach);
            if (target.Hit)
            {
                var adj = GetAdjacent(target);
                if (adj.HasValue)
                    world.SetBlock(adj.Value.X, adj.Value.Y, adj.Value.Z, GetSelectedBlock());
            }
        }
    }

    private BlockType GetSelectedBlock() =>
        player.SelectedSlot switch
        {
            0 => BlockType.Grass,
            1 => BlockType.Dirt,
            2 => BlockType.Stone,
            3 => BlockType.Cobblestone,
            4 => BlockType.Planks,
            5 => BlockType.Wood,
            6 => BlockType.Sand,
            7 => BlockType.CraftingTable,
            8 => BlockType.Leaves,
            _ => BlockType.Stone,
        };

    private (int X, int Y, int Z)? GetAdjacent(Vector3i target)
    {
        var dir = player.GetLookDirection();
        int nx = target.X + (dir.X > 0 ? 1 : dir.X < 0 ? -1 : 0);
        int ny = target.Y + (dir.Y > 0 ? 1 : dir.Y < 0 ? -1 : 0);
        int nz = target.Z + (dir.Z > 0 ? 1 : dir.Z < 0 ? -1 : 0);

        var pos = player.Position;
        float w = 0.3f, h = 1.8f;
        if (nx >= Math.Floor(pos.X - w) && nx <= Math.Floor(pos.X + w) &&
            ny >= Math.Floor(pos.Y) && ny <= Math.Floor(pos.Y + h) &&
            nz >= Math.Floor(pos.Z - w) && nz <= Math.Floor(pos.Z + w))
            return null;

        return (nx, ny, nz);
    }
}

namespace MineSharp.Utils;

using MineSharp.Blocks;
using MineSharp.World;
using OpenTK.Mathematics;

public static class Raycast
{
    private const int MaxSteps = 100;

    public static Vector3i Cast(World world, Vector3 origin, Vector3 dir, float maxDistance)
    {
        // DDA voxel traversal
        int x = (int)Math.Floor(origin.X);
        int y = (int)Math.Floor(origin.Y);
        int z = (int)Math.Floor(origin.Z);

        var stepX = dir.X > 0 ? 1 : -1;
        var stepY = dir.Y > 0 ? 1 : -1;
        var stepZ = dir.Z > 0 ? 1 : -1;

        float tDeltaX = dir.X != 0 ? Math.Abs(1f / dir.X) : float.MaxValue;
        float tDeltaY = dir.Y != 0 ? Math.Abs(1f / dir.Y) : float.MaxValue;
        float tDeltaZ = dir.Z != 0 ? Math.Abs(1f / dir.Z) : float.MaxValue;

        float tMaxX = dir.X != 0 ? ((dir.X > 0 ? x + 1 - origin.X : origin.X - x) * tDeltaX) : float.MaxValue;
        float tMaxY = dir.Y != 0 ? ((dir.Y > 0 ? y + 1 - origin.Y : origin.Y - y) * tDeltaY) : float.MaxValue;
        float tMaxZ = dir.Z != 0 ? ((dir.Z > 0 ? z + 1 - origin.Z : origin.Z - z) * tDeltaZ) : float.MaxValue;

        float distance = 0;

        for (int i = 0; i < MaxSteps && distance < maxDistance; i++)
        {
            if (BlockRegistry.IsSolid(world.GetBlock(x, y, z)))
                return new Vector3i(x, y, z, true);

            if (tMaxX < tMaxY && tMaxX < tMaxZ)
            {
                distance = tMaxX;
                tMaxX += tDeltaX;
                x += stepX;
            }
            else if (tMaxY < tMaxZ)
            {
                distance = tMaxY;
                tMaxY += tDeltaY;
                y += stepY;
            }
            else
            {
                distance = tMaxZ;
                tMaxZ += tDeltaZ;
                z += stepZ;
            }
        }

        return new Vector3i(0, 0, 0, false);
    }
}

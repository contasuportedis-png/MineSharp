namespace MineSharp.World;

using OpenTK.Mathematics;
using MineSharp.Blocks;

public class ChunkMesher
{
    private readonly List<float> vertices = new();
    private readonly List<int> indices = new();

    public ChunkMesh GenerateMesh(Chunk chunk, World world)
    {
        vertices.Clear();
        indices.Clear();

        for (int x = 0; x < World.ChunkSize; x++)
        {
            for (int y = 0; y < World.ChunkHeight; y++)
            {
                for (int z = 0; z < World.ChunkSize; z++)
                {
                    var type = chunk.GetBlock(x, y, z);
                    if (type == BlockType.Air) continue;

                    AddBlockFaces(chunk, world, x, y, z, type);
                }
            }
        }

        return new ChunkMesh(vertices.ToArray(), indices.ToArray());
    }

    private void AddBlockFaces(Chunk chunk, World world, int x, int y, int z, BlockType type)
    {
        var block = BlockRegistry.Get(type);
        int wx = chunk.WorldX + x;
        int wz = chunk.WorldZ + z;

        if (ShouldRender(world, wx + 1, y, wz, block))
            AddFace(x, y, z, Face.Right, block.TextureIds[(int)Face.Side]);

        if (ShouldRender(world, wx - 1, y, wz, block))
            AddFace(x, y, z, Face.Left, block.TextureIds[(int)Face.Side]);

        if (ShouldRender(world, wx, y + 1, wz, block))
            AddFace(x, y, z, Face.Top, block.TextureIds[(int)Face.Top]);

        if (ShouldRender(world, wx, y - 1, wz, block))
            AddFace(x, y, z, Face.Bottom, block.TextureIds[(int)Face.Bottom]);

        if (ShouldRender(world, wx, y, wz + 1, block))
            AddFace(x, y, z, Face.Front, block.TextureIds[(int)Face.Side]);

        if (ShouldRender(world, wx, y, wz - 1, block))
            AddFace(x, y, z, Face.Back, block.TextureIds[(int)Face.Side]);
    }

    private bool ShouldRender(World world, int x, int y, int z, Block current)
    {
        if (y < 0 || y >= World.ChunkHeight) return true;
        var neighbor = world.GetBlock(x, y, z);
        return neighbor == BlockType.Air || (BlockRegistry.IsTransparent(neighbor) && neighbor != current.Type);
    }

    private void AddFace(int x, int y, int z, Face face, int textureId)
    {
        int startIdx = vertices.Count / 8;

        var (v0, v1, v2, v3) = GetFaceVertices(x, y, z, face);
        var normal = GetNormal(face);

        // vertex: pos(3) + normal(3) + uv(2)
        vertices.AddRange([v0.X, v0.Y, v0.Z, normal.X, normal.Y, normal.Z, 0, 0]);
        vertices.AddRange([v1.X, v1.Y, v1.Z, normal.X, normal.Y, normal.Z, 1, 0]);
        vertices.AddRange([v2.X, v2.Y, v2.Z, normal.X, normal.Y, normal.Z, 1, 1]);
        vertices.AddRange([v3.X, v3.Y, v3.Z, normal.X, normal.Y, normal.Z, 0, 1]);

        indices.Add(startIdx);
        indices.Add(startIdx + 1);
        indices.Add(startIdx + 2);
        indices.Add(startIdx);
        indices.Add(startIdx + 2);
        indices.Add(startIdx + 3);
    }

    private static (Vector3, Vector3, Vector3, Vector3) GetFaceVertices(int x, int y, int z, Face face) => face switch
    {
        Face.Right => (new(1, 0, 1), new(1, 0, 0), new(1, 1, 0), new(1, 1, 1)),
        Face.Left => (new(0, 0, 0), new(0, 0, 1), new(0, 1, 1), new(0, 1, 0)),
        Face.Top => (new(0, 1, 1), new(1, 1, 1), new(1, 1, 0), new(0, 1, 0)),
        Face.Bottom => (new(0, 0, 0), new(1, 0, 0), new(1, 0, 1), new(0, 0, 1)),
        Face.Front => (new(0, 0, 1), new(1, 0, 1), new(1, 1, 1), new(0, 1, 1)),
        Face.Back => (new(1, 0, 0), new(0, 0, 0), new(0, 1, 0), new(1, 1, 0)),
        _ => throw new ArgumentException(),
    };

    private static Vector3 GetNormal(Face face) => face switch
    {
        Face.Right => new(1, 0, 0),
        Face.Left => new(-1, 0, 0),
        Face.Top => new(0, 1, 0),
        Face.Bottom => new(0, -1, 0),
        Face.Front => new(0, 0, 1),
        Face.Back => new(0, 0, -1),
        _ => throw new ArgumentException(),
    };

    private enum Face { Top, Bottom, Right, Left, Front, Back }
}

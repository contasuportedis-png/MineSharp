namespace MineSharp.World;

using MineSharp.Blocks;

public class Chunk
{
    public int ChunkX { get; }
    public int ChunkZ { get; }
    public int WorldX => ChunkX * World.ChunkSize;
    public int WorldZ => ChunkZ * World.ChunkSize;

    private readonly BlockType[] blocks = new BlockType[World.ChunkSize * World.ChunkSize * World.ChunkHeight];
    private ChunkMesh? mesh;
    private bool dirty = true;

    public bool IsDirty => dirty;

    public Chunk(int chunkX, int chunkZ)
    {
        ChunkX = chunkX;
        ChunkZ = chunkZ;
    }

    public BlockType GetBlock(int x, int y, int z) =>
        blocks[Index(x, y, z)];

    public void SetBlock(int x, int y, int z, BlockType type)
    {
        if (!InBounds(x, y, z)) return;
        blocks[Index(x, y, z)] = type;
    }

    public void MarkDirty() => dirty = true;
    public void ClearDirty() => dirty = false;

    public void RebuildMesh(World world)
    {
        var mesher = new ChunkMesher();
        mesh = mesher.GenerateMesh(this, world);
    }

    public void Render()
    {
        mesh?.Render();
    }

    private static int Index(int x, int y, int z) =>
        x + World.ChunkSize * (z + World.ChunkSize * y);

    private static bool InBounds(int x, int y, int z) =>
        x >= 0 && x < World.ChunkSize &&
        y >= 0 && y < World.ChunkHeight &&
        z >= 0 && z < World.ChunkSize;
}

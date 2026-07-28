namespace MineSharp.World;

using OpenTK.Mathematics;
using MineSharp.Blocks;
using MineSharp.Player;

class World
{
    private readonly Dictionary<(int cx, int cz), Chunk> chunks = new();
    private readonly WorldGenerator generator;
    private readonly HashSet<(int cx, int cz)> modifiedChunks = new();

    public int Seed { get; }
    public int RenderDistance { get; set; } = 8;
    public const int ChunkSize = 16;
    public const int ChunkHeight = 256;

    public World(int seed)
    {
        Seed = seed;
        generator = new WorldGenerator(seed);
    }

    public void GenerateSpawnArea(Player player)
    {
        EnsureChunk(0, 0);
        var pos = new Vector3(8, ChunkHeight, 8);
        for (int y = ChunkHeight - 1; y >= 0; y--)
        {
            if (GetBlock(8, y, 8) != BlockType.Air)
            {
                pos.Y = y + 2;
                break;
            }
        }
        player.SetSpawn(pos);
    }

    public BlockType GetBlock(int x, int y, int z)
    {
        if (y < 0 || y >= ChunkHeight) return BlockType.Air;
        int cx = Math.DivRem(x, ChunkSize, out int lx);
        int cz = Math.DivRem(z, ChunkSize, out int lz);
        if (lx < 0) { lx += ChunkSize; cx--; }
        if (lz < 0) { lz += ChunkSize; cz--; }
        if (!chunks.TryGetValue((cx, cz), out var chunk)) return BlockType.Air;
        return chunk.GetBlock(lx, y, lz);
    }

    public void SetBlock(int x, int y, int z, BlockType type)
    {
        if (y < 0 || y >= ChunkHeight) return;
        int cx = Math.DivRem(x, ChunkSize, out int lx);
        int cz = Math.DivRem(z, ChunkSize, out int lz);
        if (lx < 0) { lx += ChunkSize; cx--; }
        if (lz < 0) { lz += ChunkSize; cz--; }
        if (!chunks.TryGetValue((cx, cz), out var chunk)) return;
        chunk.SetBlock(lx, y, lz, type);
        chunk.MarkDirty();

        if (lx == 0) MarkNeighborDirty(cx - 1, cz);
        if (lx == ChunkSize - 1) MarkNeighborDirty(cx + 1, cz);
        if (lz == 0) MarkNeighborDirty(cx, cz - 1);
        if (lz == ChunkSize - 1) MarkNeighborDirty(cx, cz + 1);
    }

    private void MarkNeighborDirty(int cx, int cz)
    {
        if (chunks.TryGetValue((cx, cz), out var c)) c.MarkDirty();
    }

    public void Update(Vector3 playerPos)
    {
        int pcx = (int)Math.Floor(playerPos.X / (float)ChunkSize);
        int pcz = (int)Math.Floor(playerPos.Z / (float)ChunkSize);

        for (int dx = -RenderDistance; dx <= RenderDistance; dx++)
        {
            for (int dz = -RenderDistance; dz <= RenderDistance; dz++)
            {
                int cx = pcx + dx;
                int cz = pcz + dz;
                if (!chunks.ContainsKey((cx, cz)))
                    EnsureChunk(cx, cz);
            }
        }

        var toRemove = new List<(int, int)>();
        foreach (var key in chunks.Keys)
        {
            if (Math.Abs(key.Item1 - pcx) > RenderDistance + 2 ||
                Math.Abs(key.Item2 - pcz) > RenderDistance + 2)
                toRemove.Add(key);
        }
        foreach (var key in toRemove)
        {
            chunks.Remove(key);
        }

        foreach (var chunk in chunks.Values)
        {
            if (chunk.IsDirty)
            {
                chunk.RebuildMesh(this);
                chunk.ClearDirty();
            }
        }
    }

    public void Render()
    {
        foreach (var chunk in chunks.Values)
            chunk.Render();
    }

    public void EnsureChunk(int cx, int cz)
    {
        if (chunks.ContainsKey((cx, cz))) return;
        var chunk = new Chunk(cx, cz);
        generator.Generate(chunk);
        chunk.MarkDirty();
        chunks[(cx, cz)] = chunk;
    }

    public bool IsSolid(int x, int y, int z)
    {
        var b = GetBlock(x, y, z);
        return b != BlockType.Air && b != BlockType.Water;
    }
}

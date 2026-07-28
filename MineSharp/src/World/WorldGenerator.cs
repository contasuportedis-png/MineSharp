namespace MineSharp.World;

using MineSharp.Blocks;
using MineSharp.Utils;

public class WorldGenerator
{
    private readonly PerlinNoise terrainNoise;
    private readonly PerlinNoise treeNoise;
    private readonly PerlinNoise biomeNoise;
    private readonly PerlinNoise caveNoise;

    private const int BaseHeight = 64;
    private const int HeightVariation = 32;
    private const int SeaLevel = 62;

    public WorldGenerator(int seed)
    {
        terrainNoise = new PerlinNoise(seed);
        treeNoise = new PerlinNoise(seed + 1);
        biomeNoise = new PerlinNoise(seed + 2);
        caveNoise = new PerlinNoise(seed + 3);
    }

    public void Generate(Chunk chunk)
    {
        for (int x = 0; x < World.ChunkSize; x++)
        {
            for (int z = 0; z < World.ChunkSize; z++)
            {
                int worldX = chunk.WorldX + x;
                int worldZ = chunk.WorldZ + z;

                float biomeValue = biomeNoise.OctaveNoise(worldX, worldZ, 3, 0.5f, 0.001f);
                BiomeType biome = GetBiome(biomeValue);

                float heightNoise = terrainNoise.OctaveNoise(worldX, worldZ, 5, 0.5f, 0.008f);
                int height = BaseHeight + (int)(heightNoise * GetBiomeHeight(biome));

                GenerateColumn(chunk, x, z, height, biome, worldX, worldZ);
            }
        }

        chunk.MarkDirty();
    }

    private void GenerateColumn(Chunk chunk, int x, int z, int height, BiomeType biome, int worldX, int worldZ)
    {
        for (int y = 0; y < World.ChunkHeight; y++)
        {
            BlockType block = BlockType.Air;

            if (y == 0)
            {
                block = BlockType.Bedrock;
            }
            else if (y < height - 4)
            {
                block = BlockType.Stone;
                block = TryOreReplacement(block, y, worldX, worldZ);
            }
            else if (y < height - 1)
            {
                block = chunk.GetBlock(x, y - 1, z) == BlockType.Stone ? BlockType.Dirt : BlockType.Stone;
            }
            else if (y == height - 1)
            {
                if (y < SeaLevel)
                    block = BlockType.Sand;
                else
                    block = biome == BiomeType.Desert ? BlockType.Sand : BlockType.Grass;
            }
            else if (y <= SeaLevel && y >= height)
            {
                block = BlockType.Water;
            }

            if (y < height)
            {
                float cave = caveNoise.OctaveNoise(worldX + y * 7, worldZ + y * 3, 3, 0.5f, 0.04f);
                if (y < height - 1 && y > 3 && cave is > 0.4f and < 0.55f)
                    block = BlockType.Air;
            }

            chunk.SetBlock(x, y, z, block);
        }

        if (biome != BiomeType.Desert && height > SeaLevel)
        {
            TryGenerateTree(chunk, x, height, z, worldX, worldZ);
        }
    }

    private void TryGenerateTree(Chunk chunk, int x, int groundY, int z, int worldX, int worldZ)
    {
        float t = treeNoise.Noise2D(worldX * 0.1f, worldZ * 0.1f);
        if (t > 0.85f && x > 2 && x < World.ChunkSize - 3 && z > 2 && z < World.ChunkSize - 3)
        {
            int trunkHeight = 4 + (int)(t * 3);

            for (int dy = 0; dy < trunkHeight; dy++)
            {
                if (groundY + dy < World.ChunkHeight)
                    chunk.SetBlock(x, groundY + dy, z, BlockType.Wood);
            }

            int topY = groundY + trunkHeight;
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dz = -2; dz <= 2; dz++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int lx = x + dx, ly = topY + dy, lz = z + dz;
                        if (lx < 0 || lx >= World.ChunkSize || lz < 0 || lz >= World.ChunkSize || ly >= World.ChunkHeight)
                            continue;
                        if (dx == 0 && dz == 0 && dy <= 0)
                            continue;
                        if (Math.Abs(dx) + Math.Abs(dz) + Math.Abs(dy) > 3)
                            continue;
                        if (chunk.GetBlock(lx, ly, lz) == BlockType.Air)
                            chunk.SetBlock(lx, ly, lz, BlockType.Leaves);
                    }
                }
            }
        }
    }

    private BlockType TryOreReplacement(BlockType current, int y, int worldX, int worldZ)
    {
        float n = terrainNoise.Noise2D(worldX * 5f, worldZ * 5f);

        if (y < 16 && MathF.Sin(worldX * 3.1f + worldZ * 2.7f) > 0.92f)
            return BlockType.Diamond;
        if (y < 32 && n > 0.55f && n < 0.6f)
            return BlockType.Gold;
        if (y < 48 && n > 0.1f && n < 0.15f)
            return BlockType.Iron;
        if (n > 0.3f && n < 0.35f)
            return BlockType.Coal;

        return current;
    }

    private BiomeType GetBiome(float value) => value switch
    {
        < -0.3f => BiomeType.Ocean,
        < -0.1f => BiomeType.Beach,
        < 0.3f => BiomeType.Plains,
        < 0.5f => BiomeType.Forest,
        _ => BiomeType.Desert,
    };

    private float GetBiomeHeight(BiomeType b) => b switch
    {
        BiomeType.Ocean => -20,
        BiomeType.Beach => -8,
        BiomeType.Plains => 8,
        BiomeType.Forest => 12,
        BiomeType.Desert => 4,
        _ => 0,
    };

    private enum BiomeType { Ocean, Beach, Plains, Forest, Desert }
}

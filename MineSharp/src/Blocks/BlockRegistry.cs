namespace MineSharp.Blocks;

public static class BlockRegistry
{
    private static readonly Dictionary<BlockType, Block> blocks = new();

    static BlockRegistry()
    {
        Register(new Block(BlockType.Air, "Air", false, true, 0f, [0]));
        Register(new Block(BlockType.Grass, "Grass", true, false, 0.6f, [0, 2, 1]));
        Register(new Block(BlockType.Dirt, "Dirt", true, false, 0.5f, [2, 2, 2]));
        Register(new Block(BlockType.Stone, "Stone", true, false, 1.5f, [3, 3, 3]));
        Register(new Block(BlockType.Cobblestone, "Cobblestone", true, false, 2f, [4, 4, 4]));
        Register(new Block(BlockType.Wood, "Wood", true, false, 2f, [5, 5, 6]));
        Register(new Block(BlockType.Leaves, "Leaves", true, true, 0.2f, [7, 7, 7]));
        Register(new Block(BlockType.Sand, "Sand", true, false, 0.5f, [8, 8, 8]));
        Register(new Block(BlockType.Water, "Water", false, true, 100f, [9, 9, 9]));
        Register(new Block(BlockType.Coal, "Coal Ore", true, false, 3f, [10, 10, 10]));
        Register(new Block(BlockType.Iron, "Iron Ore", true, false, 3f, [11, 11, 11]));
        Register(new Block(BlockType.Gold, "Gold Ore", true, false, 3f, [12, 12, 12]));
        Register(new Block(BlockType.Diamond, "Diamond Ore", true, false, 3f, [13, 13, 13]));
        Register(new Block(BlockType.Bedrock, "Bedrock", true, false, -1f, [14, 14, 14]));
        Register(new Block(BlockType.Planks, "Planks", true, false, 2f, [15, 15, 15]));
        Register(new Block(BlockType.CraftingTable, "Crafting Table", true, false, 2.5f, [16, 17, 18]));
    }

    private static void Register(Block block) => blocks[block.Type] = block;

    public static Block Get(BlockType type) =>
        blocks.TryGetValue(type, out var b) ? b :
        throw new ArgumentException($"Unknown block type: {type}");

    public static bool IsSolid(BlockType type) =>
        type != BlockType.Air && type != BlockType.Water;

    public static bool IsTransparent(BlockType type) =>
        blocks.TryGetValue(type, out var b) && b.Transparent;
}

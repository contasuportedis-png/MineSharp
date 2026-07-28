namespace MineSharp.Crafting;

using MineSharp.Blocks;
using MineSharp.Player;

public class CraftingRecipe
{
    public BlockType[] Pattern { get; }
    public BlockType Result { get; }
    public int Count { get; }

    public CraftingRecipe(BlockType[] pattern, BlockType result, int count)
    {
        Pattern = pattern;
        Result = result;
        Count = count;
    }

    public bool Matches(ItemStack[] grid)
    {
        if (grid.Length != Pattern.Length) return false;
        for (int i = 0; i < Pattern.Length; i++)
            if (grid[i].Type != Pattern[i]) return false;
        return true;
    }
}

public class CraftingSystem
{
    private readonly List<CraftingRecipe> recipes = new();

    public CraftingSystem()
    {
        recipes.Add(new([BlockType.Wood], BlockType.Planks, 4));
        recipes.Add(new CraftingRecipe([BlockType.Planks, BlockType.Planks, BlockType.Planks, BlockType.Planks],
                       BlockType.CraftingTable, 1));
        // ponytail: more recipes (tools need item system, not just blocks - add when tool types exist)
    }

    public BlockType? TryCraft(ItemStack[] grid)
    {
        foreach (var recipe in recipes)
        {
            if (recipe.Matches(grid))
                return recipe.Result;
        }
        return null;
    }
}

namespace MineSharp.Player;

using MineSharp.Blocks;

public class Inventory
{
    public const int HotbarSize = 9;
    public const int MainSize = 27;
    public const int TotalSize = HotbarSize + MainSize;

    public ItemStack[] Slots { get; } = new ItemStack[TotalSize];

    public Inventory()
    {
        for (int i = 0; i < TotalSize; i++)
            Slots[i] = new ItemStack();
    }

    public bool AddItem(BlockType type, int count)
    {
        for (int i = 0; i < TotalSize; i++)
        {
            if (Slots[i].Type == type && Slots[i].Count < 64)
            {
                int canAdd = Math.Min(64 - Slots[i].Count, count);
                Slots[i].Count += canAdd;
                count -= canAdd;
                if (count == 0) return true;
            }
        }

        for (int i = 0; i < TotalSize; i++)
        {
            if (Slots[i].IsEmpty)
            {
                Slots[i].Type = type;
                Slots[i].Count = Math.Min(64, count);
                count -= Slots[i].Count;
                if (count == 0) return true;
            }
        }

        return count == 0;
    }

    public bool RemoveItem(BlockType type, int count)
    {
        for (int i = 0; i < TotalSize; i++)
        {
            if (Slots[i].Type == type)
            {
                int remove = Math.Min(Slots[i].Count, count);
                Slots[i].Count -= remove;
                count -= remove;
                if (Slots[i].Count == 0) Slots[i].Clear();
                if (count == 0) return true;
            }
        }
        return count == 0;
    }

    public int CountItem(BlockType type) =>
        Slots.Where(s => s.Type == type).Sum(s => s.Count);
}

public class ItemStack
{
    public BlockType Type { get; set; } = BlockType.Air;
    public int Count { get; set; } = 0;

    public bool IsEmpty => Type == BlockType.Air || Count == 0;

    public void Clear()
    {
        Type = BlockType.Air;
        Count = 0;
    }
}

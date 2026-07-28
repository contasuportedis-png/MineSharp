namespace MineSharp.Blocks;

public readonly struct Block
{
    public BlockType Type { get; }
    public string Name { get; }
    public bool Solid { get; }
    public bool Transparent { get; }
    public float Hardness { get; }
    public int[] TextureIds { get; } // top, bottom, side

    public Block(BlockType type, string name, bool solid, bool transparent, float hardness, int[] textureIds)
    {
        Type = type;
        Name = name;
        Solid = solid;
        Transparent = transparent;
        Hardness = hardness;
        TextureIds = textureIds;
    }

    public bool IsEmpty => Type == BlockType.Air;
}

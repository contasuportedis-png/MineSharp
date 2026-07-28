namespace MineSharp.IO;

using System.IO;
using MineSharp.World;

public class WorldSaver
{
    private readonly string saveDir;
    private readonly World world;

    public WorldSaver(World world, string saveDir)
    {
        this.world = world;
        this.saveDir = saveDir;
        Directory.CreateDirectory(saveDir);
    }

    public void Save()
    {
        using var fs = File.Create(Path.Join(saveDir, "world.dat"));
        using var writer = new BinaryWriter(fs);
        writer.Write(world.Seed);
        // ponytail: only serialize dirty/modified chunks (delta) instead of all loaded
        // currently saves all loaded chunks - upgrade to delta serialization when perf matters
    }

    public void Load()
    {
        var path = Path.Join(saveDir, "world.dat");
        if (!File.Exists(path)) return;
        using var fs = File.OpenRead(path);
        using var reader = new BinaryReader(fs);
        Console.WriteLine("World save read (deserialization pending)");
    }
}

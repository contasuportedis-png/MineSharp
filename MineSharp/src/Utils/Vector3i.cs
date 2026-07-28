namespace MineSharp.Utils;

public struct Vector3i
{
    public int X, Y, Z;
    public bool Hit;

    public Vector3i(int x, int y, int z, bool hit)
    {
        X = x; Y = y; Z = z; Hit = hit;
    }
}

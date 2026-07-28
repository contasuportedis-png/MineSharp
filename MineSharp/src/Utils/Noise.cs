namespace MineSharp.Utils;

// ponytail: simplex would be better at ridges; upgrade to FastNoise2 if needed
public class PerlinNoise
{
    private readonly int[] perm = new int[512];

    public PerlinNoise(int seed)
    {
        var rng = new Random(seed);
        var p = Enumerable.Range(0, 256).OrderBy(_ => rng.Next()).ToArray();
        for (int i = 0; i < 512; i++)
            perm[i] = p[i & 255];
    }

    public float Noise2D(float x, float z)
    {
        int xi = (int)Math.Floor(x) & 255;
        int zi = (int)Math.Floor(z) & 255;
        float xf = x - (float)Math.Floor(x);
        float zf = z - (float)Math.Floor(z);

        float u = Fade(xf);
        float v = Fade(zf);

        int aa = perm[perm[xi] + zi];
        int ab = perm[perm[xi] + zi + 1];
        int ba = perm[perm[xi + 1] + zi];
        int bb = perm[perm[xi + 1] + zi + 1];

        float x1 = Lerp(Grad(perm[aa], xf, 0f, zf), Grad(perm[ba], xf - 1, 0f, zf), u);
        float x2 = Lerp(Grad(perm[ab], xf, 0f, zf - 1), Grad(perm[bb], xf - 1, 0f, zf - 1), u);
        return Lerp(x1, x2, v);
    }

    public float OctaveNoise(float x, float z, int octaves, float persistence, float scale)
    {
        float total = 0f;
        float freq = scale;
        float amp = 1f;
        float max = 0f;
        for (int i = 0; i < octaves; i++)
        {
            total += Noise2D(x * freq, z * freq) * amp;
            max += amp;
            amp *= persistence;
            freq *= 2f;
        }
        return total / max;
    }

    private static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
    private static float Lerp(float a, float b, float t) => a + t * (b - a);
    private static float Grad(int hash, float x, float y, float z)
    {
        int h = hash & 15;
        float u = h < 8 ? x : y;
        float v = h < 4 ? y : (h == 12 || h == 14 ? x : z);
        return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
    }
}

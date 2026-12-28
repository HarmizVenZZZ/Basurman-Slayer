#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class NoiseTextureGenerator
{
    [MenuItem("Tools/Basurman/Generate Seamless Noise")]
    static void Generate()
    {
        const int size = 256;
        int[] freqs = { 4, 8, 16, 32 };
        float[] amps = { 1f, 0.5f, 0.25f, 0.125f };

        float total = 0f;
        foreach (float a in amps) total += a;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size, v = (float)y / size;
                float sum = 0f;
                for (int o = 0; o < freqs.Length; o++)
                    sum += TileNoise(u, v, freqs[o], 1337 + o * 71) * amps[o];
                sum /= total;
                tex.SetPixel(x, y, new Color(sum, sum, sum, 1f));
            }
        }
        tex.Apply();

        string dir = "Assets/Resources/Textures";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string path = dir + "/NoiseSeamless.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path);
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.filterMode = FilterMode.Bilinear;
            imp.mipmapEnabled = true;
            imp.sRGBTexture = false;
            imp.SaveAndReimport();
        }
        Debug.Log("Noise saved: " + path);
    }

    static float TileNoise(float u, float v, int freq, int seed)
    {
        float fx = u * freq, fy = v * freq;
        int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy);
        float tx = fx - x0, ty = fy - y0;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);

        int x1 = (x0 + 1) % freq, y1 = (y0 + 1) % freq;
        x0 %= freq; y0 %= freq;

        float a = Hash(x0, y0, seed), b = Hash(x1, y0, seed);
        float c = Hash(x0, y1, seed), d = Hash(x1, y1, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1442695041;
            h = (h ^ (h >> 13)) * 1274126177;
            h ^= h >> 16;
            return (h & 0x7fffffff) / (float)0x7fffffff;
        }
    }
}
#endif
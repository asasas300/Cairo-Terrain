using UnityEngine;

namespace CairoTerrain
{
    public static class ProceduralTextureFactory
    {
        public static void CreateWoodTextures(
            string prefix,
            Color baseColor,
            Color grainColor,
            int resolution,
            int plankCount,
            int seed,
            out Texture2D albedo,
            out Texture2D normalMap)
        {
            float[,] height = new float[resolution, resolution];
            Color[] pixels = new Color[resolution * resolution];
            float ox = (seed * 19.3f) % 200f;
            float oy = (seed * 47.7f) % 200f;

            for (int y = 0; y < resolution; y++)
            {
                float v = y / (float)resolution;
                float plankPos = v * plankCount;
                int plankIdx = Mathf.FloorToInt(plankPos);
                float plankLocal = plankPos - plankIdx;
                float seam = (plankLocal < 0.045f || plankLocal > 0.955f) ? 0f : 1f;
                float plankTint = 0.90f + 0.20f * Mathf.PerlinNoise(plankIdx * 3.7f + ox, oy);

                for (int x = 0; x < resolution; x++)
                {
                    float u = x / (float)resolution;
                    float streak = Mathf.PerlinNoise(u * 4.5f + ox + plankIdx * 11.3f, v * 34f + oy);
                    float fine = Mathf.PerlinNoise(u * 18f + oy, v * 72f + ox);
                    float g = streak * 0.72f + fine * 0.28f;

                    Color c = Color.Lerp(baseColor, grainColor, g) * plankTint;
                    c *= Mathf.Lerp(0.45f, 1.0f, seam);
                    c.a = 1f;
                    pixels[y * resolution + x] = c;
                    height[y, x] = seam * (0.45f + g * 0.55f);
                }
            }

            albedo = BuildTexture(prefix + "_Albedo", pixels, resolution, true);
            normalMap = CreateNormalFromHeight(prefix + "_Normal", height, resolution, 2.2f);
        }

        public static void CreateStoneTextures(
            string prefix,
            Color stoneA,
            Color stoneB,
            Color mortarColor,
            int resolution,
            int rows,
            int cols,
            int seed,
            out Texture2D albedo,
            out Texture2D normalMap)
        {
            float[,] height = new float[resolution, resolution];
            Color[] pixels = new Color[resolution * resolution];
            float ox = (seed * 23.1f) % 300f;
            float oy = (seed * 61.9f) % 300f;

            for (int y = 0; y < resolution; y++)
            {
                float v = y / (float)resolution;
                float rowF = v * rows;
                int row = Mathf.FloorToInt(rowF);
                float rowLocal = rowF - row;

                for (int x = 0; x < resolution; x++)
                {
                    float u = x / (float)resolution;
                    float stagger = (row % 2 == 0) ? 0f : 0.5f;
                    float colF = u * cols + stagger;
                    int col = Mathf.FloorToInt(colF);
                    float colLocal = colF - col;

                    float warp = (Mathf.PerlinNoise(u * 12f + ox, v * 12f + oy) - 0.5f) * 0.08f;
                    float rx = Mathf.Min(colLocal, 1f - colLocal) + warp;
                    float ry = Mathf.Min(rowLocal, 1f - rowLocal) + warp;
                    float edge = Mathf.Min(rx * 1.15f, ry);

                    float stoneMask = Mathf.SmoothStep(0.055f, 0.14f, edge);
                    float stoneRnd = Mathf.PerlinNoise(col * 5.3f + ox, row * 7.1f + oy);
                    float surfaceNoise = Mathf.PerlinNoise(u * 20f + ox, v * 20f + oy);

                    Color stoneCol = Color.Lerp(stoneA, stoneB, stoneRnd * 0.7f + surfaceNoise * 0.3f);
                    Color c = Color.Lerp(mortarColor, stoneCol, stoneMask);
                    c.a = 1f;
                    pixels[y * resolution + x] = c;
                    height[y, x] = stoneMask * (0.55f + surfaceNoise * 0.45f);
                }
            }

            albedo = BuildTexture(prefix + "_Albedo", pixels, resolution, true);
            normalMap = CreateNormalFromHeight(prefix + "_Normal", height, resolution, 3.2f);
        }

        public static void CreateShingleTextures(
            string prefix,
            Color shingleA,
            Color shingleB,
            int resolution,
            int seed,
            out Texture2D albedo,
            out Texture2D normalMap)
        {
            float[,] height = new float[resolution, resolution];
            Color[] pixels = new Color[resolution * resolution];
            int rows = 10;
            int cols = 8;
            float ox = (seed * 17.7f) % 250f;
            float oy = (seed * 53.3f) % 250f;

            for (int y = 0; y < resolution; y++)
            {
                float v = y / (float)resolution;
                float rf = v * rows;
                int row = Mathf.FloorToInt(rf);
                float rl = rf - row;

                for (int x = 0; x < resolution; x++)
                {
                    float u = x / (float)resolution;
                    float cf = u * cols + (row % 2 == 0 ? 0f : 0.5f);
                    int col = Mathf.FloorToInt(cf);
                    float cl = cf - col;

                    float gapX = (cl < 0.04f || cl > 0.96f) ? 0.25f : 1f;
                    float overlapShade = Mathf.Lerp(0.62f, 1.05f, rl);
                    float rnd = Mathf.PerlinNoise(col * 4.1f + ox, row * 6.3f + oy);
                    float grain = Mathf.PerlinNoise(u * 14f + ox, v * 48f + oy);

                    Color c = Color.Lerp(shingleA, shingleB, rnd * 0.65f + grain * 0.35f) * overlapShade * gapX;
                    c.a = 1f;
                    pixels[y * resolution + x] = c;
                    height[y, x] = gapX * (0.25f + rl * 0.65f + grain * 0.1f);
                }
            }

            albedo = BuildTexture(prefix + "_Albedo", pixels, resolution, true);
            normalMap = CreateNormalFromHeight(prefix + "_Normal", height, resolution, 2.8f);
        }

        public static Texture2D CreateNormalFromAlbedo(string texName, Texture2D albedo, float strength = 2.2f)
        {
            int res = albedo.width;
            Color[] src = albedo.GetPixels();
            float[,] height = new float[res, res];
            for (int y = 0; y < res; y++)
            {
                for (int x = 0; x < res; x++)
                {
                    Color c = src[y * res + x];
                    height[y, x] = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                }
            }
            return CreateNormalFromHeight(texName, height, res, strength);
        }

        public static Texture2D CreateNormalFromHeight(string texName, float[,] height, int res, float strength)
        {
            Color[] pixels = new Color[res * res];
            for (int y = 0; y < res; y++)
            {
                int ym = (y - 1 + res) % res;
                int yp = (y + 1) % res;
                for (int x = 0; x < res; x++)
                {
                    int xm = (x - 1 + res) % res;
                    int xp = (x + 1) % res;

                    float dx = (height[y, xp] - height[y, xm]) * strength;
                    float dy = (height[yp, x] - height[ym, x]) * strength;

                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    pixels[y * res + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }

            Texture2D normal = new Texture2D(res, res, TextureFormat.RGBA32, true, true);
            normal.name = texName;
            normal.wrapMode = TextureWrapMode.Repeat;
            normal.filterMode = FilterMode.Bilinear;
            normal.SetPixels(pixels);
            normal.Apply(true, false);
            return normal;
        }

        private static Texture2D BuildTexture(string name, Color[] pixels, int resolution, bool repeat)
        {
            Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, true);
            tex.name = name;
            tex.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.SetPixels(pixels);
            tex.Apply(true, false);
            return tex;
        }
    }
}

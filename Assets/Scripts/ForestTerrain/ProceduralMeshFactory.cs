using System.Collections.Generic;
using UnityEngine;

namespace CairoTerrain
{
    public static class ProceduralMeshFactory
    {
        public static Mesh CreateGableRoofMesh(float width, float length, float ridgeHeight, float thickness)
        {
            float hw = width * 0.5f;
            float hl = length * 0.5f;

            // Sloped roof shell made of two thick panels meeting at the ridge
            Vector3 leftEave = new Vector3(-hw, 0f, 0f);
            Vector3 rightEave = new Vector3(hw, 0f, 0f);
            Vector3 ridge = new Vector3(0f, ridgeHeight, 0f);

            Vector3 leftSlopeDir = (ridge - leftEave).normalized;
            Vector3 leftNormal = new Vector3(-leftSlopeDir.y, leftSlopeDir.x, 0f).normalized;

            Vector3 rightSlopeDir = (rightEave - ridge).normalized;
            Vector3 rightNormal = new Vector3(-rightSlopeDir.y, rightSlopeDir.x, 0f).normalized;

            Vector3 tLeft = leftNormal * thickness;
            Vector3 tRight = rightNormal * thickness;
            Vector3 ridgeTop = ridge + Vector3.up * (thickness / Mathf.Max(0.35f, leftNormal.y));

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            // Helper to add a flat-shaded quad (counter-clockwise looking from outside)
            void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = verts.Count;
                verts.Add(a);
                verts.Add(b);
                verts.Add(c);
                verts.Add(d);
                uvs.Add(new Vector2(0f, 0f));
                uvs.Add(new Vector2(1f, 0f));
                uvs.Add(new Vector2(1f, 1f));
                uvs.Add(new Vector2(0f, 1f));
                tris.Add(i);
                tris.Add(i + 1);
                tris.Add(i + 2);
                tris.Add(i);
                tris.Add(i + 2);
                tris.Add(i + 3);
            }

            Vector3 lfBot = new Vector3(-hw, 0f, -hl);
            Vector3 lbBot = new Vector3(-hw, 0f, hl);
            Vector3 rfBot = new Vector3(hw, 0f, -hl);
            Vector3 rbBot = new Vector3(hw, 0f, hl);
            Vector3 mfBot = new Vector3(0f, ridgeHeight, -hl);
            Vector3 mbBot = new Vector3(0f, ridgeHeight, hl);

            Vector3 lfTop = lfBot + tLeft;
            Vector3 lbTop = lbBot + tLeft;
            Vector3 rfTop = rfBot + tRight;
            Vector3 rbTop = rbBot + tRight;
            Vector3 mfTop = new Vector3(0f, ridgeTop.y, -hl);
            Vector3 mbTop = new Vector3(0f, ridgeTop.y, hl);

            // Top slopes
            AddQuad(lfTop, lbTop, mbTop, mfTop);
            AddQuad(mfTop, mbTop, rbTop, rfTop);

            // Underside slopes
            AddQuad(lfBot, mfBot, mbBot, lbBot);
            AddQuad(mfBot, rfBot, rbBot, mbBot);

            // Left & right eave edges
            AddQuad(lfBot, lbBot, lbTop, lfTop);
            AddQuad(rbBot, rfBot, rfTop, rbTop);

            // Front & back gable thickness edges
            AddQuad(lfBot, lfTop, mfTop, mfBot);
            AddQuad(mfBot, mfTop, rfTop, rfBot);
            AddQuad(lbTop, lbBot, mbBot, mbTop);
            AddQuad(mbTop, mbBot, rbBot, rbTop);

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralGableRoof";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateGableWallMesh(float width, float height, float depth)
        {
            float hw = width * 0.5f;
            float hd = depth * 0.5f;

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            void AddTri(Vector3 a, Vector3 b, Vector3 c)
            {
                int i = verts.Count;
                verts.Add(a);
                verts.Add(b);
                verts.Add(c);
                uvs.Add(new Vector2(0f, 0f));
                uvs.Add(new Vector2(1f, 0f));
                uvs.Add(new Vector2(0.5f, 1f));
                tris.Add(i);
                tris.Add(i + 1);
                tris.Add(i + 2);
            }

            void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = verts.Count;
                verts.Add(a);
                verts.Add(b);
                verts.Add(c);
                verts.Add(d);
                uvs.Add(new Vector2(0f, 0f));
                uvs.Add(new Vector2(1f, 0f));
                uvs.Add(new Vector2(1f, 1f));
                uvs.Add(new Vector2(0f, 1f));
                tris.Add(i);
                tris.Add(i + 1);
                tris.Add(i + 2);
                tris.Add(i);
                tris.Add(i + 2);
                tris.Add(i + 3);
            }

            Vector3 fl = new Vector3(-hw, 0f, -hd);
            Vector3 fr = new Vector3(hw, 0f, -hd);
            Vector3 ft = new Vector3(0f, height, -hd);

            Vector3 bl = new Vector3(-hw, 0f, hd);
            Vector3 br = new Vector3(hw, 0f, hd);
            Vector3 bt = new Vector3(0f, height, hd);

            // Front and back triangular gables
            AddTri(fl, ft, fr);
            AddTri(br, bt, bl);

            // Sloped sides
            AddQuad(fl, bl, bt, ft);
            AddQuad(ft, bt, br, fr);

            // Bottom cap
            AddQuad(fl, fr, br, bl);

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralGableWall";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateConeMesh(float bottomRadius, float topRadius, float height, int segments = 7)
        {
            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            float step = Mathf.PI * 2f / segments;

            for (int i = 0; i < segments; i++)
            {
                float a0 = i * step;
                float a1 = (i + 1) * step;

                Vector3 b0 = new Vector3(Mathf.Cos(a0) * bottomRadius, 0f, Mathf.Sin(a0) * bottomRadius);
                Vector3 b1 = new Vector3(Mathf.Cos(a1) * bottomRadius, 0f, Mathf.Sin(a1) * bottomRadius);
                Vector3 t0 = new Vector3(Mathf.Cos(a0) * topRadius, height, Mathf.Sin(a0) * topRadius);
                Vector3 t1 = new Vector3(Mathf.Cos(a1) * topRadius, height, Mathf.Sin(a1) * topRadius);

                int idx = verts.Count;
                if (topRadius <= 0.001f)
                {
                    verts.Add(b0);
                    verts.Add(new Vector3(0f, height, 0f));
                    verts.Add(b1);
                    uvs.Add(new Vector2(0f, 0f));
                    uvs.Add(new Vector2(0.5f, 1f));
                    uvs.Add(new Vector2(1f, 0f));
                    tris.Add(idx);
                    tris.Add(idx + 1);
                    tris.Add(idx + 2);
                }
                else
                {
                    verts.Add(b0);
                    verts.Add(t0);
                    verts.Add(t1);
                    verts.Add(b1);
                    uvs.Add(new Vector2(0f, 0f));
                    uvs.Add(new Vector2(0f, 1f));
                    uvs.Add(new Vector2(1f, 1f));
                    uvs.Add(new Vector2(1f, 0f));
                    tris.Add(idx);
                    tris.Add(idx + 1);
                    tris.Add(idx + 2);
                    tris.Add(idx);
                    tris.Add(idx + 2);
                    tris.Add(idx + 3);
                }

                // Bottom cap triangle
                int cIdx = verts.Count;
                verts.Add(Vector3.zero);
                verts.Add(b0);
                verts.Add(b1);
                uvs.Add(new Vector2(0.5f, 0.5f));
                uvs.Add(new Vector2(0f, 0f));
                uvs.Add(new Vector2(1f, 0f));
                tris.Add(cIdx);
                tris.Add(cIdx + 1);
                tris.Add(cIdx + 2);
            }

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralCone";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateLowPolyRockMesh(int seed, float radius = 1f)
        {
            // Perturbed subdivided octahedron for crisp stylized forest boulders
            System.Random rng = new System.Random(seed);
            float ox = (float)rng.NextDouble() * 100f;
            float oy = (float)rng.NextDouble() * 100f;

            Vector3[] baseVerts =
            {
                Vector3.up, Vector3.down,
                Vector3.left, Vector3.right,
                Vector3.forward, Vector3.back
            };

            int[] baseTris =
            {
                0, 4, 3,  0, 3, 5,  0, 5, 2,  0, 2, 4,
                1, 3, 4,  1, 5, 3,  1, 2, 5,  1, 4, 2
            };

            List<Vector3> currentVerts = new List<Vector3>(baseVerts);
            List<int> currentTris = new List<int>(baseTris);

            // Subdivide once (32 triangles -> great stylized boulder silhouette)
            Dictionary<long, int> midpointCache = new Dictionary<long, int>();
            int GetMidpoint(int i0, int i1)
            {
                long min = Mathf.Min(i0, i1);
                long max = Mathf.Max(i0, i1);
                long key = (min << 32) | max;
                if (midpointCache.TryGetValue(key, out int existing))
                {
                    return existing;
                }
                Vector3 mid = ((currentVerts[i0] + currentVerts[i1]) * 0.5f).normalized;
                int index = currentVerts.Count;
                currentVerts.Add(mid);
                midpointCache[key] = index;
                return index;
            }

            List<int> subTris = new List<int>();
            for (int t = 0; t < currentTris.Count; t += 3)
            {
                int a = currentTris[t];
                int b = currentTris[t + 1];
                int c = currentTris[t + 2];
                int ab = GetMidpoint(a, b);
                int bc = GetMidpoint(b, c);
                int ca = GetMidpoint(c, a);

                subTris.Add(a);  subTris.Add(ab); subTris.Add(ca);
                subTris.Add(b);  subTris.Add(bc); subTris.Add(ab);
                subTris.Add(c);  subTris.Add(ca); subTris.Add(bc);
                subTris.Add(ab); subTris.Add(bc); subTris.Add(ca);
            }

            // Displace vertices with organic noise and flatten bottom slightly
            for (int i = 0; i < currentVerts.Count; i++)
            {
                Vector3 d = currentVerts[i].normalized;
                float n = Mathf.PerlinNoise(d.x * 1.8f + ox, d.z * 1.8f + oy);
                float n2 = Mathf.PerlinNoise(d.y * 2.1f + oy, d.x * 2.1f + ox);
                float scale = radius * (0.72f + 0.45f * (n * 0.6f + n2 * 0.4f));
                Vector3 pos = d * scale;
                if (pos.y < -radius * 0.35f)
                {
                    pos.y = -radius * 0.35f;
                }
                currentVerts[i] = pos;
            }

            // Convert to flat-shaded vertices
            List<Vector3> flatVerts = new List<Vector3>(subTris.Count);
            List<int> flatTris = new List<int>(subTris.Count);
            List<Vector2> flatUvs = new List<Vector2>(subTris.Count);
            for (int i = 0; i < subTris.Count; i++)
            {
                flatVerts.Add(currentVerts[subTris[i]]);
                flatTris.Add(i);
                flatUvs.Add(new Vector2((i % 3) == 1 ? 1f : 0f, (i % 3) == 2 ? 1f : 0f));
            }

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralRock_" + seed;
            mesh.SetVertices(flatVerts);
            mesh.SetTriangles(flatTris, 0);
            mesh.SetUVs(0, flatUvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateGrassTuftMesh(int blades = 5, float height = 0.55f, float spread = 0.25f)
        {
            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            for (int i = 0; i < blades; i++)
            {
                float angle = (i / (float)blades) * Mathf.PI * 2f + i * 0.37f;
                float dirX = Mathf.Cos(angle);
                float dirZ = Mathf.Sin(angle);
                Vector3 right = new Vector3(-dirZ, 0f, dirX) * 0.055f;
                Vector3 lean = new Vector3(dirX, 0f, dirZ) * spread;
                float bladeHeight = height * (0.75f + 0.35f * ((i * 7) % 5) / 4f);

                Vector3 baseCenter = new Vector3(dirX, 0f, dirZ) * 0.06f;
                Vector3 bL = baseCenter - right;
                Vector3 bR = baseCenter + right;
                Vector3 tip = baseCenter + lean + Vector3.up * bladeHeight;

                // Front face
                int idx = verts.Count;
                verts.Add(bL);
                verts.Add(tip);
                verts.Add(bR);
                uvs.Add(new Vector2(0f, 0f));
                uvs.Add(new Vector2(0.5f, 1f));
                uvs.Add(new Vector2(1f, 0f));
                tris.Add(idx);
                tris.Add(idx + 1);
                tris.Add(idx + 2);

                // Back face so grass is visible from both sides
                int backIdx = verts.Count;
                verts.Add(bR);
                verts.Add(tip);
                verts.Add(bL);
                uvs.Add(new Vector2(1f, 0f));
                uvs.Add(new Vector2(0.5f, 1f));
                uvs.Add(new Vector2(0f, 0f));
                tris.Add(backIdx);
                tris.Add(backIdx + 1);
                tris.Add(backIdx + 2);
            }

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralGrassTuft";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateWaterDiscMesh(float radius, int rings = 14, int segments = 36)
        {
            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            verts.Add(Vector3.zero);
            uvs.Add(new Vector2(0.5f, 0.5f));

            for (int r = 1; r <= rings; r++)
            {
                float rf = r / (float)rings;
                float rad = rf * radius;
                for (int s = 0; s < segments; s++)
                {
                    float a = (s / (float)segments) * Mathf.PI * 2f;
                    float cx = Mathf.Cos(a);
                    float cz = Mathf.Sin(a);
                    verts.Add(new Vector3(cx * rad, 0f, cz * rad));
                    uvs.Add(new Vector2(0.5f + cx * 0.5f * rf, 0.5f + cz * 0.5f * rf));
                }
            }

            // Inner ring fan (clockwise viewed from +Y)
            for (int s = 0; s < segments; s++)
            {
                int next = (s + 1) % segments;
                tris.Add(0);
                tris.Add(1 + next);
                tris.Add(1 + s);
            }

            for (int r = 1; r < rings; r++)
            {
                int ringStart = 1 + (r - 1) * segments;
                int nextRingStart = 1 + r * segments;
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    int a = ringStart + s;
                    int b = ringStart + next;
                    int c = nextRingStart + s;
                    int d = nextRingStart + next;

                    tris.Add(a);
                    tris.Add(b);
                    tris.Add(d);

                    tris.Add(a);
                    tris.Add(d);
                    tris.Add(c);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralWaterDisc";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateRowboatMesh()
        {
            // Sculpted cozy low-poly wooden rowboat hull (double-sided walls + flat floor)
            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            void AddDoubleQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int i = verts.Count;
                verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
                uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(1f, 0f));
                uvs.Add(new Vector2(1f, 1f)); uvs.Add(new Vector2(0f, 1f));
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
                tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);

                int j = verts.Count;
                verts.Add(d); verts.Add(c); verts.Add(b); verts.Add(a);
                uvs.Add(new Vector2(0f, 1f)); uvs.Add(new Vector2(1f, 1f));
                uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(0f, 0f));
                tris.Add(j); tris.Add(j + 1); tris.Add(j + 2);
                tris.Add(j); tris.Add(j + 2); tris.Add(j + 3);
            }

            float[] zStations = { -1.45f, -0.85f, 0f, 0.85f, 1.55f };
            float[] halfBotW = { 0.14f, 0.44f, 0.56f, 0.40f, 0.04f };
            float[] halfTopW = { 0.28f, 0.66f, 0.78f, 0.60f, 0.08f };
            float[] botY = { 0.06f, 0.0f, 0.0f, 0.02f, 0.16f };
            float[] topY = { 0.48f, 0.44f, 0.42f, 0.46f, 0.58f };

            for (int s = 0; s < zStations.Length - 1; s++)
            {
                Vector3 lb0 = new Vector3(-halfBotW[s], botY[s], zStations[s]);
                Vector3 rb0 = new Vector3(halfBotW[s], botY[s], zStations[s]);
                Vector3 lt0 = new Vector3(-halfTopW[s], topY[s], zStations[s]);
                Vector3 rt0 = new Vector3(halfTopW[s], topY[s], zStations[s]);

                Vector3 lb1 = new Vector3(-halfBotW[s + 1], botY[s + 1], zStations[s + 1]);
                Vector3 rb1 = new Vector3(halfBotW[s + 1], botY[s + 1], zStations[s + 1]);
                Vector3 lt1 = new Vector3(-halfTopW[s + 1], topY[s + 1], zStations[s + 1]);
                Vector3 rt1 = new Vector3(halfTopW[s + 1], topY[s + 1], zStations[s + 1]);

                // Bottom hull
                AddDoubleQuad(lb0, lb1, rb1, rb0);
                // Left hull wall
                AddDoubleQuad(lb0, lt0, lt1, lb1);
                // Right hull wall
                AddDoubleQuad(rb0, rb1, rt1, rt0);
            }

            // Stern transom cap
            AddDoubleQuad(
                new Vector3(-halfBotW[0], botY[0], zStations[0]),
                new Vector3(halfBotW[0], botY[0], zStations[0]),
                new Vector3(halfTopW[0], topY[0], zStations[0]),
                new Vector3(-halfTopW[0], topY[0], zStations[0]));

            Mesh mesh = new Mesh();
            mesh.name = "ProceduralRowboat";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Texture2D CreateProceduralGroundTexture(
            string texName,
            Color baseColor,
            Color accentColor,
            Color speckColor,
            int resolution,
            float scale,
            int seed)
        {
            Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, true);
            tex.name = texName;
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[resolution * resolution];
            float ox = (seed * 37.13f) % 500f;
            float oy = (seed * 91.77f) % 500f;

            for (int y = 0; y < resolution; y++)
            {
                float v = y / (float)resolution;
                for (int x = 0; x < resolution; x++)
                {
                    float u = x / (float)resolution;

                    // Tileable periodic noise using torus sampling approximation
                    float n1 = SeamlessNoise(u, v, scale, ox, oy);
                    float n2 = SeamlessNoise(u, v, scale * 2.5f, ox + 41.2f, oy + 19.8f);
                    float n3 = SeamlessNoise(u, v, scale * 6.0f, ox + 13.7f, oy + 83.4f);

                    Color c = Color.Lerp(baseColor, accentColor, n1 * 0.7f + n2 * 0.3f);
                    if (n3 > 0.68f)
                    {
                        c = Color.Lerp(c, speckColor, (n3 - 0.68f) * 2.2f);
                    }

                    c.a = 1f;
                    pixels[y * resolution + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(true, false);
            return tex;
        }

        public static Texture2D CreateSoftParticleTexture(int resolution = 64)
        {
            Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            tex.name = "SoftSmokePuff";
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[resolution * resolution];
            float half = resolution * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha * (3f - 2f * alpha);
                    pixels[y * resolution + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, false);
            return tex;
        }

        private static float SeamlessNoise(float u, float v, float freq, float ox, float oy)
        {
            // Blend 4 offset samples for clean tileable ground texture
            float s00 = Mathf.PerlinNoise(u * freq + ox, v * freq + oy);
            float s10 = Mathf.PerlinNoise((u - 1f) * freq + ox, v * freq + oy);
            float s01 = Mathf.PerlinNoise(u * freq + ox, (v - 1f) * freq + oy);
            float s11 = Mathf.PerlinNoise((u - 1f) * freq + ox, (v - 1f) * freq + oy);

            float wx = u * u * (3f - 2f * u);
            float wy = v * v * (3f - 2f * v);

            float top = Mathf.Lerp(s00, s10, wx);
            float bot = Mathf.Lerp(s01, s11, wx);
            return Mathf.Lerp(top, bot, wy);
        }
    }
}

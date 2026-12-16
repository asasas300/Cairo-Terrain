using UnityEngine;

namespace CairoTerrain
{
    public class ForestBirdController : MonoBehaviour
    {
        public Vector3 orbitCenter;
        public float orbitRadius = 26f;
        public float orbitHeight = 20f;
        public float angularSpeed = 0.22f;
        public float phaseOffset = 0f;
        public Transform leftWing;
        public Transform rightWing;
        public float flapSpeed = 6.5f;

        private void Update()
        {
            float angle = Time.time * angularSpeed + phaseOffset;
            float nextAngle = angle + 0.05f;

            Vector3 pos = GetOrbitPosition(angle);
            Vector3 nextPos = GetOrbitPosition(nextAngle);

            transform.position = pos;
            Vector3 dir = (nextPos - pos).normalized;
            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(0f, 0f, -14f);
            }

            float flap = Mathf.Sin(Time.time * flapSpeed + phaseOffset * 3f) * 32f;
            if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
            if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
        }

        private Vector3 GetOrbitPosition(float angle)
        {
            float bob = Mathf.Sin(angle * 2.5f + phaseOffset) * 2.1f;
            return orbitCenter + new Vector3(Mathf.Cos(angle) * orbitRadius, orbitHeight + bob, Mathf.Sin(angle) * orbitRadius);
        }
    }

    public class ForestButterflyController : MonoBehaviour
    {
        public Vector3 homePosition;
        public float wanderRadius = 3.2f;
        public float speed = 1.4f;
        public Transform leftWing;
        public Transform rightWing;

        private float phase;

        private void Start()
        {
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float t = Time.time * speed + phase;
            Vector3 offset = new Vector3(
                Mathf.Sin(t * 0.9f) * wanderRadius,
                0.85f + Mathf.Sin(t * 2.7f) * 0.45f,
                Mathf.Cos(t * 0.72f) * wanderRadius);

            Vector3 targetPos = homePosition + offset;
            Vector3 moveDir = targetPos - transform.position;
            if (moveDir.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir.normalized, Vector3.up), Time.deltaTime * 6f);
            }
            transform.position = targetPos;

            float flap = Mathf.Sin(Time.time * 18f + phase) * 52f;
            if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
            if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
        }
    }

    public static class ForestWildlifeBuilder
    {
        public static ParticleSystem BuildWildlifeAndAtmosphereParticles(
            Transform parent,
            Vector3 clearingCenter,
            Terrain terrain,
            ForestMaterialPalette materials,
            int seed)
        {
            GameObject wildlifeRoot = new GameObject("ForestWildlife");
            wildlifeRoot.transform.SetParent(parent, false);

            float groundY = terrain != null ? terrain.SampleHeight(clearingCenter) + terrain.transform.position.y : clearingCenter.y;
            System.Random rng = new System.Random(seed + 888);

            // 1. Soaring woodland bird flock above the canopy
            for (int i = 0; i < 6; i++)
            {
                GameObject bird = new GameObject("WoodlandBird_" + i);
                bird.transform.SetParent(wildlifeRoot.transform, false);

                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "Body";
                body.transform.SetParent(bird.transform, false);
                body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                body.transform.localScale = new Vector3(0.14f, 0.28f, 0.14f);
                RemoveCollider(body);
                body.GetComponent<Renderer>().sharedMaterial = materials.BirdDark;

                GameObject lwPivot = new GameObject("LeftWing");
                lwPivot.transform.SetParent(bird.transform, false);
                GameObject lw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lw.transform.SetParent(lwPivot.transform, false);
                lw.transform.localPosition = new Vector3(-0.34f, 0f, 0f);
                lw.transform.localScale = new Vector3(0.68f, 0.03f, 0.22f);
                RemoveCollider(lw);
                lw.GetComponent<Renderer>().sharedMaterial = materials.BirdDark;

                GameObject rwPivot = new GameObject("RightWing");
                rwPivot.transform.SetParent(bird.transform, false);
                GameObject rw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rw.transform.SetParent(rwPivot.transform, false);
                rw.transform.localPosition = new Vector3(0.34f, 0f, 0f);
                rw.transform.localScale = new Vector3(0.68f, 0.03f, 0.22f);
                RemoveCollider(rw);
                rw.GetComponent<Renderer>().sharedMaterial = materials.BirdDark;

                ForestBirdController ctrl = bird.AddComponent<ForestBirdController>();
                ctrl.orbitCenter = clearingCenter;
                ctrl.orbitRadius = 20f + (float)rng.NextDouble() * 18f;
                ctrl.orbitHeight = groundY + 17f + (float)rng.NextDouble() * 8f;
                ctrl.angularSpeed = 0.16f + (float)rng.NextDouble() * 0.11f;
                ctrl.phaseOffset = (i / 6f) * Mathf.PI * 2f;
                ctrl.flapSpeed = 5.2f + (float)rng.NextDouble() * 2.5f;
                ctrl.leftWing = lwPivot.transform;
                ctrl.rightWing = rwPivot.transform;
            }

            // 2. Fluttering clearing butterflies around wildflower areas
            Material[] wingColors = { materials.FlowerYellow, materials.FlowerPink, materials.FlowerWhite };
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                float r = 6.5f + (float)rng.NextDouble() * 7.5f;
                Vector3 home = clearingCenter + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                home.y = terrain != null ? terrain.SampleHeight(home) + terrain.transform.position.y + 0.5f : groundY + 0.5f;

                GameObject bfly = new GameObject("Butterfly_" + i);
                bfly.transform.SetParent(wildlifeRoot.transform, false);
                bfly.transform.position = home;

                Material wingMat = wingColors[i % wingColors.Length];
                GameObject lwP = new GameObject("LeftWing");
                lwP.transform.SetParent(bfly.transform, false);
                GameObject lw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lw.transform.SetParent(lwP.transform, false);
                lw.transform.localPosition = new Vector3(-0.08f, 0f, 0f);
                lw.transform.localScale = new Vector3(0.14f, 0.01f, 0.12f);
                RemoveCollider(lw);
                lw.GetComponent<Renderer>().sharedMaterial = wingMat;

                GameObject rwP = new GameObject("RightWing");
                rwP.transform.SetParent(bfly.transform, false);
                GameObject rw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rw.transform.SetParent(rwP.transform, false);
                rw.transform.localPosition = new Vector3(0.08f, 0f, 0f);
                rw.transform.localScale = new Vector3(0.14f, 0.01f, 0.12f);
                RemoveCollider(rw);
                rw.GetComponent<Renderer>().sharedMaterial = wingMat;

                ForestButterflyController bc = bfly.AddComponent<ForestButterflyController>();
                bc.homePosition = home;
                bc.wanderRadius = 2.4f + (float)rng.NextDouble() * 2.2f;
                bc.speed = 1.1f + (float)rng.NextDouble() * 0.7f;
                bc.leftWing = lwP.transform;
                bc.rightWing = rwP.transform;
            }

            // 3. Drifting sunlit forest fireflies / pollen motes across the clearing & pond
            GameObject fireflyObj = new GameObject("ForestFireflies");
            fireflyObj.transform.SetParent(wildlifeRoot.transform, false);
            fireflyObj.transform.position = new Vector3(clearingCenter.x - 5f, groundY + 2.2f, clearingCenter.z - 4f);

            ParticleSystem fireflies = fireflyObj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule fMain = fireflies.main;
            fMain.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.0f);
            fMain.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            fMain.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
            fMain.startColor = new Color(1.0f, 0.92f, 0.45f, 0.92f);
            fMain.maxParticles = 140;

            ParticleSystem.EmissionModule fEm = fireflies.emission;
            fEm.rateOverTime = 8f;

            ParticleSystem.ShapeModule fShape = fireflies.shape;
            fShape.shapeType = ParticleSystemShapeType.Box;
            fShape.scale = new Vector3(44f, 4.5f, 44f);

            ParticleSystem.NoiseModule fNoise = fireflies.noise;
            fNoise.enabled = true;
            fNoise.strength = 0.55f;
            fNoise.frequency = 0.45f;

            ParticleSystem.ColorOverLifetimeModule fCol = fireflies.colorOverLifetime;
            fCol.enabled = true;
            Gradient fg = new Gradient();
            fg.SetKeys(
                new[] { new GradientColorKey(new Color(1.0f, 0.94f, 0.50f), 0f), new GradientColorKey(new Color(0.82f, 1.0f, 0.42f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.35f), new GradientAlphaKey(0.85f, 0.7f), new GradientAlphaKey(0f, 1f) });
            fCol.color = fg;

            ParticleSystemRenderer fRend = fireflyObj.GetComponent<ParticleSystemRenderer>();
            fRend.sharedMaterial = materials.SmokeParticle;
            fRend.renderMode = ParticleSystemRenderMode.Billboard;

            // 4. Gently drifting falling autumn/sunlit leaves over the clearing
            GameObject leavesObj = new GameObject("FallingLeaves");
            leavesObj.transform.SetParent(wildlifeRoot.transform, false);
            leavesObj.transform.position = new Vector3(clearingCenter.x, groundY + 13f, clearingCenter.z);

            ParticleSystem leaves = leavesObj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule lMain = leaves.main;
            lMain.startLifetime = new ParticleSystem.MinMaxCurve(9f, 14f);
            lMain.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            lMain.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.24f);
            lMain.gravityModifier = 0.05f;
            lMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.76f, 0.56f, 0.18f), new Color(0.38f, 0.58f, 0.22f));
            lMain.maxParticles = 60;

            ParticleSystem.EmissionModule lEm = leaves.emission;
            lEm.rateOverTime = 4.5f;

            ParticleSystem.ShapeModule lShape = leaves.shape;
            lShape.shapeType = ParticleSystemShapeType.Box;
            lShape.scale = new Vector3(38f, 2f, 38f);

            ParticleSystem.NoiseModule lNoise = leaves.noise;
            lNoise.enabled = true;
            lNoise.strength = 0.75f;
            lNoise.frequency = 0.3f;

            ParticleSystemRenderer lRend = leavesObj.GetComponent<ParticleSystemRenderer>();
            lRend.sharedMaterial = materials.SmokeParticle;

            return fireflies;
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null) return;
            if (Application.isPlaying) Object.Destroy(col);
            else Object.DestroyImmediate(col);
        }
    }
}

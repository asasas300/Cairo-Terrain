using UnityEngine;
using UnityEngine.Rendering;

namespace CairoTerrain
{
    public class ForestAtmosphereController : MonoBehaviour
    {
        [Header("Time of Day (0 = Midnight, 6 = Dawn, 12 = Noon, 16.5 = Golden Hour, 19 = Dusk)")]
        [Range(0f, 24f)]
        public float timeOfDay = 16.4f;
        public bool autoCycle = false;
        public float dayLengthSeconds = 240f;

        [Header("References")]
        public Light sunLight;
        public Material skyboxMaterial;
        public ParticleSystem firefliesParticles;

        private float targetTimeOfDay;
        private bool transitioning;

        // Preset hours when player presses T: Golden Hour -> Sunset -> Starry Night -> Crisp Morning
        private static readonly float[] TimePresets = { 16.4f, 18.75f, 22.5f, 8.8f };
        private int presetIndex = 0;

        private void Start()
        {
            targetTimeOfDay = timeOfDay;
            if (sunLight == null) sunLight = RenderSettings.sun;
            if (skyboxMaterial != null) RenderSettings.skybox = skyboxMaterial;
            ApplyAtmosphere(timeOfDay);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.T))
            {
                presetIndex = (presetIndex + 1) % TimePresets.Length;
                targetTimeOfDay = TimePresets[presetIndex];
                transitioning = true;
            }

            if (transitioning)
            {
                float diff = Mathf.DeltaAngle(timeOfDay * 15f, targetTimeOfDay * 15f) / 15f;
                if (Mathf.Abs(diff) < 0.03f)
                {
                    timeOfDay = targetTimeOfDay;
                    transitioning = false;
                }
                else
                {
                    timeOfDay = (timeOfDay + diff * Time.deltaTime * 3.2f + 24f) % 24f;
                }
                ApplyAtmosphere(timeOfDay);
            }
            else if (autoCycle && dayLengthSeconds > 1f)
            {
                timeOfDay = (timeOfDay + (24f / dayLengthSeconds) * Time.deltaTime) % 24f;
                ApplyAtmosphere(timeOfDay);
            }
        }

        public void ApplyAtmosphere(float hour)
        {
            // Sun elevation: rises at 6, peaks at 12, sets at 18
            float sunAngle = (hour - 6f) * 15f;
            float sunHeight = Mathf.Sin(sunAngle * Mathf.Deg2Rad); // -1 at midnight, +1 at noon

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(sunAngle, -42f, 0f);
                float dayT = Mathf.Clamp01((sunHeight + 0.08f) / 0.55f);
                float sunsetT = Mathf.Clamp01(1f - Mathf.Abs(sunHeight - 0.14f) / 0.28f);

                Color noonColor = new Color(1.0f, 0.96f, 0.88f);
                Color sunsetColor = new Color(1.0f, 0.58f, 0.30f);
                Color moonColor = new Color(0.55f, 0.68f, 0.95f);

                Color litColor = Color.Lerp(noonColor, sunsetColor, sunsetT * 0.85f);
                sunLight.color = Color.Lerp(moonColor, litColor, dayT);
                sunLight.intensity = Mathf.Lerp(0.18f, 1.25f, dayT);
            }

            float daylight = Mathf.Clamp01((sunHeight + 0.12f) / 0.48f);
            float golden = Mathf.Clamp01(1f - Mathf.Abs(sunHeight - 0.12f) / 0.30f);
            float nightFactor = Mathf.Clamp01((-sunHeight + 0.08f) / 0.35f);

            Color topDay = new Color(0.18f, 0.44f, 0.74f);
            Color topSunset = new Color(0.24f, 0.28f, 0.52f);
            Color topNight = new Color(0.03f, 0.05f, 0.12f);

            Color horDay = new Color(0.76f, 0.86f, 0.84f);
            Color horSunset = new Color(0.96f, 0.58f, 0.36f);
            Color horNight = new Color(0.08f, 0.12f, 0.20f);

            Color topCol = Color.Lerp(topNight, Color.Lerp(topDay, topSunset, golden * 0.65f), daylight);
            Color horCol = Color.Lerp(horNight, Color.Lerp(horDay, horSunset, golden * 0.85f), daylight);
            Color cloudCol = Color.Lerp(new Color(0.16f, 0.20f, 0.30f), Color.Lerp(Color.white, new Color(1.0f, 0.78f, 0.56f), golden), daylight);

            if (skyboxMaterial != null && skyboxMaterial.HasProperty("_TopColor"))
            {
                skyboxMaterial.SetColor("_TopColor", topCol);
                skyboxMaterial.SetColor("_HorizonColor", horCol);
                skyboxMaterial.SetColor("_CloudColor", cloudCol);
                skyboxMaterial.SetFloat("_StarIntensity", nightFactor);
                RenderSettings.skybox = skyboxMaterial;
            }

            // Harmonious fog and trilight ambient
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Color.Lerp(horCol, topCol, 0.18f);
            RenderSettings.fogDensity = Mathf.Lerp(0.0075f, 0.0115f, nightFactor);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.11f, 0.16f, 0.28f), Color.Lerp(new Color(0.55f, 0.72f, 0.86f), new Color(0.75f, 0.54f, 0.44f), golden * 0.6f), daylight);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.08f, 0.11f, 0.16f), new Color(0.48f, 0.54f, 0.44f), daylight);
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.05f, 0.06f, 0.08f), new Color(0.24f, 0.26f, 0.19f), daylight);

            // Boost golden fireflies at twilight & night
            if (firefliesParticles != null)
            {
                ParticleSystem.EmissionModule em = firefliesParticles.emission;
                em.rateOverTime = Mathf.Lerp(4.5f, 22f, Mathf.Max(golden * 0.6f, nightFactor));
            }
        }
    }
}

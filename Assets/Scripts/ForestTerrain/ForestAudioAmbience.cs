using UnityEngine;

namespace CairoTerrain
{
    public class ForestAudioAmbience : MonoBehaviour
    {
        public Vector3 campfireWorldPos;
        public Vector3 pondWorldPos;
        public CampfireController campfire;

        [Range(0f, 1f)] public float windVolume = 0.16f;
        [Range(0f, 1f)] public float birdVolume = 0.18f;
        [Range(0f, 1f)] public float fireVolume = 0.26f;
        [Range(0f, 1f)] public float waterVolume = 0.20f;

        private void Start()
        {
            // 1. Soft forest breeze (2D ambient loop)
            AudioSource wind = CreateLoopingSource("Ambience_ForestWind", transform.position, false, 1f, 50f, windVolume);
            wind.clip = GenerateFilteredNoiseClip("ForestWind", 6f, 0.045f, 0.35f);
            wind.Play();

            // 2. Occasional gentle distant birdsong
            AudioSource birds = CreateLoopingSource("Ambience_Birdsong", transform.position, false, 1f, 50f, birdVolume);
            birds.clip = GenerateBirdsongClip("ForestBirds", 8f);
            birds.Play();

            // 3. Spatialized crackling campfire
            AudioSource fireSrc = CreateLoopingSource("Ambience_Campfire", campfireWorldPos, true, 1.5f, 18f, fireVolume);
            fireSrc.clip = GenerateCampfireCrackleClip("CampfireCrackle", 4f);
            if (campfire != null)
            {
                campfire.crackleAudio = fireSrc;
                if (campfire.isLit) fireSrc.Play();
            }
            else
            {
                fireSrc.Play();
            }

            // 4. Spatialized gentle pond water lapping
            AudioSource waterSrc = CreateLoopingSource("Ambience_PondWater", pondWorldPos, true, 3f, 24f, waterVolume);
            waterSrc.clip = GenerateFilteredNoiseClip("PondLap", 5f, 0.09f, 0.6f);
            waterSrc.Play();
        }

        private AudioSource CreateLoopingSource(string name, Vector3 pos, bool spatial, float minDist, float maxDist, float vol)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            AudioSource src = go.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.volume = vol;
            src.spatialBlend = spatial ? 1f : 0f;
            src.minDistance = minDist;
            src.maxDistance = maxDist;
            src.rolloffMode = AudioRolloffMode.Linear;
            return src;
        }

        private static AudioClip GenerateFilteredNoiseClip(string name, float duration, float smoothing, float swellRate)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            System.Random rng = new System.Random(name.GetHashCode());
            float lp = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sr;
                float raw = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp + smoothing * (raw - lp);
                float swell = 0.65f + 0.35f * Mathf.Sin(t * Mathf.PI * 2f * swellRate / duration);
                data[i] = lp * swell;
            }

            ApplyLoopCrossfade(data, sr / 4);
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateCampfireCrackleClip(string name, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            System.Random rng = new System.Random(1337);
            float rumble = 0f;

            for (int i = 0; i < samples; i++)
            {
                float raw = (float)(rng.NextDouble() * 2.0 - 1.0);
                rumble = rumble + 0.03f * (raw - rumble);
                float pop = rng.NextDouble() < 0.0022 ? (float)(rng.NextDouble() * 1.4 - 0.7) : 0f;
                data[i] = Mathf.Clamp(rumble * 0.7f + pop * 0.85f, -1f, 1f);
            }

            ApplyLoopCrossfade(data, sr / 5);
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip GenerateBirdsongClip(string name, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];

            // Place 4 gentle musical woodland chirps across the 8-second loop
            float[] chirpStarts = { 0.8f, 2.5f, 4.9f, 6.4f };
            float[] baseFreqs = { 2650f, 3100f, 2400f, 2900f };

            for (int c = 0; c < chirpStarts.Length; c++)
            {
                int notes = (c % 2 == 0) ? 2 : 3;
                for (int n = 0; n < notes; n++)
                {
                    float noteStart = chirpStarts[c] + n * 0.14f;
                    float noteDur = 0.095f;
                    int startIdx = Mathf.RoundToInt(noteStart * sr);
                    int len = Mathf.RoundToInt(noteDur * sr);
                    float f0 = baseFreqs[c] + n * 240f;

                    for (int k = 0; k < len && startIdx + k < samples; k++)
                    {
                        float p = k / (float)len;
                        float env = Mathf.Sin(p * Mathf.PI);
                        float freq = f0 + Mathf.Sin(p * Mathf.PI) * 520f;
                        data[startIdx + k] += Mathf.Sin(2f * Mathf.PI * freq * (k / (float)sr)) * env * 0.28f;
                    }
                }
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip GenerateFootstepClip(string name, bool isLanding)
        {
            const int sr = 22050;
            float dur = isLanding ? 0.16f : 0.11f;
            int samples = Mathf.RoundToInt(sr * dur);
            float[] data = new float[samples];
            System.Random rng = new System.Random(name.GetHashCode());
            float lp = 0f;

            for (int i = 0; i < samples; i++)
            {
                float p = i / (float)samples;
                float env = Mathf.Pow(1f - p, isLanding ? 2.1f : 2.8f);
                float raw = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp + (isLanding ? 0.12f : 0.22f) * (raw - lp);
                float thud = Mathf.Sin(2f * Mathf.PI * (isLanding ? 95f : 130f) * (i / (float)sr)) * 0.35f;
                data[i] = (lp * 0.9f + thud) * env;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void ApplyLoopCrossfade(float[] data, int fadeSamples)
        {
            fadeSamples = Mathf.Min(fadeSamples, data.Length / 4);
            for (int i = 0; i < fadeSamples; i++)
            {
                float t = i / (float)fadeSamples;
                int endIdx = data.Length - fadeSamples + i;
                data[i] = Mathf.Lerp(data[endIdx], data[i], t);
            }
        }
    }
}

using UnityEngine;

namespace CairoTerrain
{
    public interface IForestInteractable
    {
        string GetPromptText();
        void Interact();
        Vector3 GetInteractionPoint();
    }

    public class InteractableDoor : MonoBehaviour, IForestInteractable
    {
        public float closedAngleY = 0f;
        public float openAngleY = -102f;
        public float swingSpeed = 5.5f;
        public bool isOpen = false;

        private float currentAngle;

        private void Start()
        {
            currentAngle = isOpen ? openAngleY : closedAngleY;
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }

        private void Update()
        {
            float target = isOpen ? openAngleY : closedAngleY;
            if (Mathf.Abs(currentAngle - target) > 0.05f)
            {
                currentAngle = Mathf.Lerp(currentAngle, target, Time.deltaTime * swingSpeed);
                transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
            }
        }

        public string GetPromptText()
        {
            return isOpen ? "[E] Close Door" : "[E] Open Door";
        }

        public void Interact()
        {
            isOpen = !isOpen;
        }

        public Vector3 GetInteractionPoint()
        {
            return transform.position + transform.right * 0.5f + Vector3.up * 1.0f;
        }
    }

    public class CampfireController : MonoBehaviour, IForestInteractable
    {
        public Light fireLight;
        public ParticleSystem flameParticles;
        public ParticleSystem emberParticles;
        public Renderer emberCoreRenderer;
        public AudioSource crackleAudio;
        public bool isLit = true;
        public float baseIntensity = 2.6f;

        private float noiseOffset;

        private void Start()
        {
            noiseOffset = Random.Range(0f, 100f);
            ApplyLitState();
        }

        private void Update()
        {
            if (fireLight != null && isLit)
            {
                float flicker = Mathf.PerlinNoise(Time.time * 6.5f + noiseOffset, noiseOffset);
                fireLight.intensity = baseIntensity * (0.82f + flicker * 0.38f);
            }
        }

        public string GetPromptText()
        {
            return isLit ? "[E] Extinguish Campfire" : "[E] Light Campfire";
        }

        public void Interact()
        {
            isLit = !isLit;
            ApplyLitState();
        }

        public Vector3 GetInteractionPoint()
        {
            return transform.position + Vector3.up * 0.6f;
        }

        private void ApplyLitState()
        {
            if (fireLight != null) fireLight.enabled = isLit;
            if (emberCoreRenderer != null) emberCoreRenderer.enabled = isLit;

            if (flameParticles != null)
            {
                if (isLit) flameParticles.Play();
                else flameParticles.Stop();
            }

            if (emberParticles != null)
            {
                if (isLit) emberParticles.Play();
                else emberParticles.Stop();
            }

            if (crackleAudio != null)
            {
                if (isLit && !crackleAudio.isPlaying) crackleAudio.Play();
                else if (!isLit && crackleAudio.isPlaying) crackleAudio.Pause();
            }
        }
    }

    public class WarmLightFlicker : MonoBehaviour
    {
        public float baseIntensity = 1.6f;
        public float flickerAmount = 0.14f;
        public float speed = 4.2f;

        private Light cachedLight;
        private float seed;

        private void Awake()
        {
            cachedLight = GetComponent<Light>();
            seed = Random.Range(0f, 200f);
            if (cachedLight != null)
            {
                baseIntensity = cachedLight.intensity;
            }
        }

        private void Update()
        {
            if (cachedLight == null) return;
            float n = Mathf.PerlinNoise(Time.time * speed + seed, seed) - 0.5f;
            cachedLight.intensity = Mathf.Max(0.1f, baseIntensity + n * flickerAmount * 2f);
        }
    }

    public class FloatingBob : MonoBehaviour
    {
        public float bobAmplitude = 0.055f;
        public float bobSpeed = 1.5f;
        public float tiltAngle = 2.6f;

        private Vector3 startPos;
        private Quaternion startRot;
        private float phase;

        private void Start()
        {
            startPos = transform.position;
            startRot = transform.rotation;
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            float t = Time.time * bobSpeed + phase;
            transform.position = startPos + Vector3.up * (Mathf.Sin(t) * bobAmplitude);
            Quaternion sway = Quaternion.Euler(Mathf.Sin(t * 0.8f) * tiltAngle, 0f, Mathf.Cos(t * 0.7f) * tiltAngle);
            transform.rotation = startRot * sway;
        }
    }
}

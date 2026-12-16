using UnityEngine;

namespace CairoTerrain
{
    public class ForestCameraController : MonoBehaviour
    {
        public float moveSpeed = 12f;
        public float sprintMultiplier = 2.2f;
        public float lookSensitivity = 2.4f;
        public float minHeightAboveTerrain = 1.6f;

        private float yaw;
        private float pitch;

        private void Start()
        {
            Vector3 euler = transform.eulerAngles;
            yaw = euler.y;
            pitch = euler.x > 180f ? euler.x - 360f : euler.x;
        }

        private void Update()
        {
            // Hold right mouse button to look around
            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * lookSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
                pitch = Mathf.Clamp(pitch, -80f, 80f);
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            // WASD / Arrow movement, Q/E vertical
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            float up = 0f;
            if (Input.GetKey(KeyCode.E)) up += 1f;
            if (Input.GetKey(KeyCode.Q)) up -= 1f;

            float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? sprintMultiplier : 1f);
            Vector3 move = (transform.forward * v + transform.right * h + Vector3.up * up) * (speed * Time.deltaTime);
            Vector3 nextPos = transform.position + move;

            // Keep camera gracefully above the terrain surface
            Terrain terrain = Terrain.activeTerrain;
            if (terrain != null)
            {
                float groundY = terrain.SampleHeight(nextPos) + terrain.transform.position.y;
                if (nextPos.y < groundY + minHeightAboveTerrain)
                {
                    nextPos.y = groundY + minHeightAboveTerrain;
                }
            }

            transform.position = nextPos;
        }
    }
}

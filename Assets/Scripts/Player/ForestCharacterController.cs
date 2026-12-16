using UnityEngine;

namespace CairoTerrain
{
    public enum MovementState
    {
        Idle,
        Walking,
        Running,
        Crouching,
        Jumping,
        Falling
    }

    [RequireComponent(typeof(CharacterController))]
    public class ForestCharacterController : MonoBehaviour
    {
        [Header("Movement Speeds")]
        public float walkSpeed = 4.8f;
        public float runSpeed = 8.6f;
        public float crouchSpeed = 2.4f;
        public float acceleration = 14f;
        public float airControl = 0.45f;
        public float turnSmoothSpeed = 12f;

        [Header("Jumping & Gravity")]
        public float jumpHeight = 1.65f;
        public float gravity = -22f;
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.12f;

        [Header("Crouching")]
        public float standingHeight = 1.8f;
        public float crouchHeight = 1.05f;
        public float crouchTransitionSpeed = 10f;
        public LayerMask ceilingCheckMask = ~0;

        [Header("Camera")]
        public Transform cameraTransform;
        public bool firstPersonMode = false;
        public float mouseSensitivity = 2.6f;
        public float thirdPersonDistance = 5.2f;
        public float thirdPersonShoulderHeight = 1.55f;
        public float firstPersonEyeOffset = 0.18f;
        public float minPitch = -45f;
        public float maxPitch = 72f;
        public float cameraCollisionRadius = 0.25f;

        [Header("Visual Rig (Optional)")]
        public Transform visualRoot;
        public Transform torso;
        public Transform head;
        public Transform leftArm;
        public Transform rightArm;
        public Transform leftLeg;
        public Transform rightLeg;

        [Header("Interaction & Footsteps")]
        public float interactDistance = 3.2f;
        public float footstepVolume = 0.28f;

        public MovementState CurrentState { get; private set; } = MovementState.Idle;
        public bool IsCrouching { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsGrounded { get; private set; }

        private CharacterController controller;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private bool crouchToggled;
        private float currentHeight;

        private float cameraYaw;
        private float cameraPitch = 14f;
        private float walkCycle;
        private Renderer[] visualRenderers;

        private AudioSource footstepSource;
        private AudioClip stepClip;
        private AudioClip landClip;
        private float stepTimer;
        private bool wasGrounded = true;
        private IForestInteractable activeInteractable;
        private float nextInteractScanTime;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            currentHeight = standingHeight;
            ApplyControllerHeight(standingHeight);
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            if (cameraTransform != null)
            {
                // Disable free-fly camera script if present so it doesn't fight player controls
                ForestCameraController flyCam = cameraTransform.GetComponent<ForestCameraController>();
                if (flyCam != null)
                {
                    flyCam.enabled = false;
                }
            }

            cameraYaw = transform.eulerAngles.y;

            if (visualRoot != null)
            {
                visualRenderers = visualRoot.GetComponentsInChildren<Renderer>(true);
            }

            footstepSource = gameObject.AddComponent<AudioSource>();
            footstepSource.spatialBlend = 0f;
            footstepSource.playOnAwake = false;
            stepClip = ForestAudioAmbience.GenerateFootstepClip("PlayerStep", false);
            landClip = ForestAudioAmbience.GenerateFootstepClip("PlayerLand", true);

            ApplyViewModeVisibility();
        }

        private void Update()
        {
            HandleCursorAndViewToggle();
            HandleCameraInput();
            HandleCrouchInput();
            HandleJumpInput();
            UpdateMovement();
            UpdateState();
            UpdateFootsteps();
            UpdateInteraction();
            UpdateCameraTransform();
            UpdateProceduralAnimation();
        }

        private void HandleCursorAndViewToggle()
        {
            if (Input.GetKeyDown(KeyCode.V))
            {
                firstPersonMode = !firstPersonMode;
                ApplyViewModeVisibility();
            }

            // Click in Game View to lock cursor for smooth mouse look; press Esc to release
            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void HandleCameraInput()
        {
            bool allowMouseLook = Cursor.lockState == CursorLockMode.Locked || Input.GetMouseButton(1);
            if (!allowMouseLook)
            {
                return;
            }

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            cameraYaw += mouseX;
            cameraPitch = Mathf.Clamp(cameraPitch - mouseY, minPitch, maxPitch);
        }

        private void HandleCrouchInput()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                crouchToggled = !crouchToggled;
            }

            bool holdCrouch = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            bool wantsCrouch = holdCrouch || crouchToggled;

            if (wantsCrouch)
            {
                IsCrouching = true;
            }
            else if (IsCrouching && CanStandUp())
            {
                IsCrouching = false;
            }

            float targetHeight = IsCrouching ? crouchHeight : standingHeight;
            currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * crouchTransitionSpeed);
            ApplyControllerHeight(currentHeight);
        }

        private bool CanStandUp()
        {
            float radius = Mathf.Max(0.1f, controller.radius - 0.04f);
            Vector3 bottom = transform.position + Vector3.up * (currentHeight - radius);
            float checkDistance = standingHeight - currentHeight + 0.08f;
            if (checkDistance <= 0.01f)
            {
                return true;
            }

            // Ignore self colliders while checking headroom above the character
            RaycastHit[] hits = Physics.SphereCastAll(bottom, radius, Vector3.up, checkDistance, ceilingCheckMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                if (!hits[i].transform.IsChildOf(transform) && hits[i].transform != transform)
                {
                    return false;
                }
            }
            return true;
        }

        private void ApplyControllerHeight(float height)
        {
            controller.height = height;
            controller.center = new Vector3(0f, height * 0.5f, 0f);
        }

        private void HandleJumpInput()
        {
            if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space))
            {
                // If crouched with headroom, standing + jumping feels natural
                if (IsCrouching && CanStandUp())
                {
                    crouchToggled = false;
                    IsCrouching = false;
                }
                jumpBufferTimer = jumpBufferTime;
            }
            else
            {
                jumpBufferTimer -= Time.deltaTime;
            }
        }

        private void UpdateMovement()
        {
            IsGrounded = controller.isGrounded;

            if (IsGrounded)
            {
                coyoteTimer = coyoteTime;
                if (verticalVelocity < 0f)
                {
                    verticalVelocity = -2.5f;
                }
            }
            else
            {
                coyoteTimer -= Time.deltaTime;
            }

            float inputX = Input.GetAxisRaw("Horizontal");
            float inputZ = Input.GetAxisRaw("Vertical");
            Vector3 inputDir = new Vector3(inputX, 0f, inputZ);
            if (inputDir.sqrMagnitude > 1f)
            {
                inputDir.Normalize();
            }

            // Move relative to camera yaw
            Quaternion yawRot = Quaternion.Euler(0f, cameraYaw, 0f);
            Vector3 moveDir = yawRot * inputDir;

            bool wantsRun = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            IsRunning = wantsRun && !IsCrouching && inputDir.sqrMagnitude > 0.01f;

            float targetSpeed = IsCrouching ? crouchSpeed : (IsRunning ? runSpeed : walkSpeed);
            Vector3 targetHorizontal = moveDir * targetSpeed;

            float accel = IsGrounded ? acceleration : acceleration * airControl;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetHorizontal, accel * Time.deltaTime);

            // Rotate character toward travel direction (3rd person) or camera yaw (1st person)
            if (firstPersonMode)
            {
                transform.rotation = yawRot;
            }
            else if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSmoothSpeed * Time.deltaTime);
            }

            // Execute buffered jump within coyote window
            if (jumpBufferTimer > 0f && coyoteTimer > 0f && !IsCrouching)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
                IsGrounded = false;
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 frameMove = horizontalVelocity + Vector3.up * verticalVelocity;
            CollisionFlags flags = controller.Move(frameMove * Time.deltaTime);

            // Cancel upward velocity if hitting a ceiling
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            {
                verticalVelocity = 0f;
            }

            IsGrounded = controller.isGrounded;
        }

        private void UpdateState()
        {
            float planarSpeed = new Vector3(horizontalVelocity.x, 0f, horizontalVelocity.z).magnitude;

            if (!IsGrounded)
            {
                CurrentState = verticalVelocity > 0.2f ? MovementState.Jumping : MovementState.Falling;
            }
            else if (IsCrouching)
            {
                CurrentState = MovementState.Crouching;
            }
            else if (planarSpeed < 0.15f)
            {
                CurrentState = MovementState.Idle;
            }
            else if (IsRunning)
            {
                CurrentState = MovementState.Running;
            }
            else
            {
                CurrentState = MovementState.Walking;
            }
        }

        private void UpdateCameraTransform()
        {
            if (cameraTransform == null)
            {
                return;
            }

            Quaternion camRot = Quaternion.Euler(cameraPitch, cameraYaw, 0f);

            if (firstPersonMode)
            {
                Vector3 eyePos = transform.position + Vector3.up * (currentHeight - firstPersonEyeOffset);
                cameraTransform.position = eyePos;
                cameraTransform.rotation = camRot;
                return;
            }

            float crouchHeightRatio = currentHeight / standingHeight;
            Vector3 pivot = transform.position + Vector3.up * (thirdPersonShoulderHeight * crouchHeightRatio);
            Vector3 desiredOffset = camRot * new Vector3(0f, 0f, -thirdPersonDistance);

            float finalDist = thirdPersonDistance;
            RaycastHit hit;
            if (Physics.SphereCast(pivot, cameraCollisionRadius, desiredOffset.normalized, out hit, thirdPersonDistance, ceilingCheckMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(transform) && hit.transform != transform)
                {
                    finalDist = Mathf.Clamp(hit.distance - 0.1f, 0.9f, thirdPersonDistance);
                }
            }

            cameraTransform.position = pivot + desiredOffset.normalized * finalDist;
            cameraTransform.rotation = camRot;
        }

        private void UpdateProceduralAnimation()
        {
            if (visualRoot == null)
            {
                return;
            }

            float crouchRatio = Mathf.InverseLerp(standingHeight, crouchHeight, currentHeight);
            float planarSpeed = new Vector3(horizontalVelocity.x, 0f, horizontalVelocity.z).magnitude;

            // Squat visual rig down when crouching
            float bodyScaleY = Mathf.Lerp(1f, 0.66f, crouchRatio);
            visualRoot.localScale = new Vector3(1f, bodyScaleY, 1f);

            if (planarSpeed > 0.15f && IsGrounded)
            {
                float freq = IsRunning ? 12.5f : (IsCrouching ? 6.5f : 8.5f);
                walkCycle += Time.deltaTime * freq;
            }
            else
            {
                walkCycle = Mathf.Lerp(walkCycle, 0f, Time.deltaTime * 8f);
            }

            float swingAmp = IsGrounded
                ? Mathf.Clamp01(planarSpeed / walkSpeed) * (IsRunning ? 42f : (IsCrouching ? 18f : 28f))
                : 16f;

            float swing = IsGrounded ? Mathf.Sin(walkCycle) * swingAmp : 0f;
            float bob = IsGrounded && planarSpeed > 0.15f ? Mathf.Abs(Mathf.Sin(walkCycle)) * (IsRunning ? 0.08f : 0.045f) : 0f;

            visualRoot.localPosition = new Vector3(0f, bob, 0f);

            if (torso != null)
            {
                float forwardLean = IsCrouching ? 18f : (IsRunning ? 11f : 0f);
                torso.localRotation = Quaternion.Lerp(torso.localRotation, Quaternion.Euler(forwardLean, 0f, 0f), Time.deltaTime * 10f);
            }

            if (leftLeg != null && rightLeg != null)
            {
                float lAngle = IsGrounded ? swing : -24f;
                float rAngle = IsGrounded ? -swing : 18f;
                leftLeg.localRotation = Quaternion.Euler(lAngle, 0f, 0f);
                rightLeg.localRotation = Quaternion.Euler(rAngle, 0f, 0f);
            }

            if (leftArm != null && rightArm != null)
            {
                float lAngle = IsGrounded ? -swing * 0.85f : -30f;
                float rAngle = IsGrounded ? swing * 0.85f : -30f;
                leftArm.localRotation = Quaternion.Euler(lAngle, 0f, 0f);
                rightArm.localRotation = Quaternion.Euler(rAngle, 0f, 0f);
            }
        }

        private void ApplyViewModeVisibility()
        {
            if (visualRenderers == null)
            {
                return;
            }

            bool visible = !firstPersonMode;
            for (int i = 0; i < visualRenderers.Length; i++)
            {
                if (visualRenderers[i] != null)
                {
                    visualRenderers[i].enabled = visible;
                }
            }
        }

        private void UpdateFootsteps()
        {
            if (footstepSource == null) return;

            if (!wasGrounded && IsGrounded)
            {
                footstepSource.pitch = Random.Range(0.90f, 1.05f);
                footstepSource.PlayOneShot(landClip, footstepVolume * 1.25f);
            }
            wasGrounded = IsGrounded;

            float planarSpeed = new Vector3(horizontalVelocity.x, 0f, horizontalVelocity.z).magnitude;
            if (!IsGrounded || planarSpeed < 0.35f)
            {
                stepTimer = 0.08f;
                return;
            }

            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                footstepSource.pitch = IsRunning ? Random.Range(1.05f, 1.22f) : (IsCrouching ? Random.Range(0.76f, 0.88f) : Random.Range(0.92f, 1.08f));
                float vol = IsCrouching ? footstepVolume * 0.45f : (IsRunning ? footstepVolume * 1.15f : footstepVolume);
                footstepSource.PlayOneShot(stepClip, vol);
                stepTimer = IsRunning ? 0.30f : (IsCrouching ? 0.56f : 0.44f);
            }
        }

        private void UpdateInteraction()
        {
            if (Time.time >= nextInteractScanTime)
            {
                nextInteractScanTime = Time.time + 0.12f;
                activeInteractable = FindNearestInteractable();
            }

            if (activeInteractable != null && Input.GetKeyDown(KeyCode.E))
            {
                activeInteractable.Interact();
            }
        }

        private IForestInteractable FindNearestInteractable()
        {
            MonoBehaviour[] all = FindObjectsOfType<MonoBehaviour>();
            IForestInteractable best = null;
            float bestDist = interactDistance;
            Vector3 playerCenter = transform.position + Vector3.up * 1.0f;

            for (int i = 0; i < all.Length; i++)
            {
                IForestInteractable candidate = all[i] as IForestInteractable;
                if (candidate == null) continue;
                float d = Vector3.Distance(playerCenter, candidate.GetInteractionPoint());
                if (d < bestDist)
                {
                    bestDist = d;
                    best = candidate;
                }
            }
            return best;
        }

        private void OnGUI()
        {
            if (activeInteractable == null)
            {
                return;
            }

            string prompt = activeInteractable.GetPromptText();
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 14;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;

            float w = 210f;
            float h = 34f;
            GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height - 76f, w, h), prompt, style);
        }
    }
}

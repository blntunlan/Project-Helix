using UnityEngine;

namespace ProjectHelix.Gameplay
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputController))]
    public sealed class FpsPrototypeMotor : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float jumpHeight = 1.2f;
        [Min(0f)] [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private float groundAcceleration = 25f;
        [SerializeField] private float airAcceleration = 7f;
        [SerializeField] private float maxAirSpeed = 7.5f;
        [Range(0f, 1f)] [SerializeField] private float airMouseSteer = 0.35f;

        private CharacterController controller;
        private PlayerInputController inputController;
        private Vector3 planarVelocity;
        private float verticalVelocity;
        private float previousYaw;
        private JumpBuffer jumpBuffer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            inputController = GetComponent<PlayerInputController>();
            if (inputController == null)
            {
                inputController = gameObject.AddComponent<PlayerInputController>();
            }

            previousYaw = transform.eulerAngles.y;
            jumpBuffer = new JumpBuffer(jumpBufferTime);
        }

        private void Update()
        {
            var input = inputController.Move;
            if (inputController.JumpIsPressed)
            {
                jumpBuffer.Queue();
            }

            var jumpRequested = jumpBuffer.TryConsume(controller.isGrounded);

            var currentYaw = transform.eulerAngles.y;
            var yawDelta = Mathf.DeltaAngle(previousYaw, currentYaw);
            previousYaw = currentYaw;

            var desiredDirection = transform.TransformDirection(new Vector3(input.x, 0f, input.y).normalized);

            if (controller.isGrounded)
            {
                var desiredPlanarVelocity = desiredDirection * moveSpeed;
                planarVelocity = BunnyHopVelocity.ResolveGrounded(
                    planarVelocity,
                    desiredPlanarVelocity,
                    groundAcceleration * Time.deltaTime,
                    jumpRequested);
            }
            else if (desiredDirection.sqrMagnitude > 0f)
            {
                planarVelocity += desiredDirection * airAcceleration * Time.deltaTime;
                planarVelocity = Vector3.ClampMagnitude(planarVelocity, maxAirSpeed);
            }

            if (!controller.isGrounded && planarVelocity.sqrMagnitude > 0f)
            {
                planarVelocity = Quaternion.AngleAxis(yawDelta * airMouseSteer, Vector3.up) * planarVelocity;
            }

            if (controller.isGrounded)
            {
                if (verticalVelocity < 0f)
                {
                    verticalVelocity = -2f;
                }

                if (jumpRequested)
                {
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
            jumpBuffer.Tick(Time.deltaTime);
        }
    }
}

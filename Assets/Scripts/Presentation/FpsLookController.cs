using ProjectHelix.Gameplay;
using UnityEngine;

namespace ProjectHelix.Presentation
{
    [RequireComponent(typeof(PlayerInputController))]
    public sealed class FpsLookController : MonoBehaviour
    {
        [SerializeField] private Transform viewTransform;
        [SerializeField] private float sensitivity = 0.12f;

        private PlayerInputController inputController;
        private float pitch;

        private void Awake()
        {
            inputController = GetComponent<PlayerInputController>();
            if (inputController == null)
            {
                inputController = gameObject.AddComponent<PlayerInputController>();
            }
        }

        public void Configure(Transform newViewTransform, PlayerInputController configuredInput = null)
        {
            viewTransform = newViewTransform;
            inputController = configuredInput ?? inputController;
        }

        private void Update()
        {
            if (viewTransform == null || inputController == null)
            {
                return;
            }

            var delta = inputController.Look * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
            transform.Rotate(Vector3.up, delta.x, Space.Self);
            viewTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}

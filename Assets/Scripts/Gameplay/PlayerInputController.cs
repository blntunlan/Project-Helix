using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectHelix.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputController : MonoBehaviour
    {
        private const string PlayerMapName = "Player";
        private const string MoveActionName = "Move";
        private const string LookActionName = "Look";
        private const string JumpActionName = "Jump";

        [SerializeField] private bool lockCursorInGameplay = true;

        private InputActionMap playerMap;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;

        public bool IsGameplayEnabled { get; private set; }

        public Vector2 Move => IsGameplayEnabled ? moveAction?.ReadValue<Vector2>() ?? Vector2.zero : Vector2.zero;

        public Vector2 Look => IsGameplayEnabled ? lookAction?.ReadValue<Vector2>() ?? Vector2.zero : Vector2.zero;

        public bool JumpWasPressedThisFrame => IsGameplayEnabled && jumpAction != null && jumpAction.WasPressedThisFrame();

        public bool JumpIsPressed => IsGameplayEnabled && jumpAction != null && jumpAction.IsPressed();

        private void Awake()
        {
            ResolveActions();
        }

        private void OnEnable()
        {
            SetGameplayEnabled(true);
        }

        private void OnDisable()
        {
            SetGameplayEnabled(false);
        }

        public void SetGameplayEnabled(bool enabled)
        {
            if (playerMap == null)
            {
                ResolveActions();
            }

            IsGameplayEnabled = enabled && playerMap != null;
            if (IsGameplayEnabled)
            {
                playerMap.Enable();
            }
            else
            {
                playerMap?.Disable();
            }

            if (!lockCursorInGameplay || !Application.isPlaying)
            {
                return;
            }

            Cursor.lockState = IsGameplayEnabled ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !IsGameplayEnabled;
        }

        private void ResolveActions()
        {
            var actions = InputSystem.actions;
            if (actions == null)
            {
                Debug.LogError("[Project Helix] Project-wide Input Actions are not configured.", this);
                return;
            }

            playerMap = actions.FindActionMap(PlayerMapName, true);
            moveAction = playerMap.FindAction(MoveActionName, true);
            lookAction = playerMap.FindAction(LookActionName, true);
            jumpAction = playerMap.FindAction(JumpActionName, true);
        }
    }
}

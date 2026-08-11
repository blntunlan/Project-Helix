using ProjectHelix.Core;
using ProjectHelix.Infrastructure;
using UnityEngine;

namespace ProjectHelix.Bootstrap
{
    [DefaultExecutionOrder(-10000)]
    public sealed class HelixApplicationRoot : MonoBehaviour
    {
        private static HelixApplicationRoot instance;

        private ApplicationLifecycle lifecycle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateRoot()
        {
            if (instance != null)
            {
                return;
            }

            var root = new GameObject("[Project Helix]");
            root.AddComponent<HelixApplicationRoot>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            lifecycle = ComposeApplication();
            lifecycle.Initialize();
            lifecycle.Start();
        }

        private void OnDestroy()
        {
            if (instance != this)
            {
                return;
            }

            lifecycle?.Dispose();
            lifecycle = null;
            instance = null;
        }

        private static ApplicationLifecycle ComposeApplication()
        {
            IApplicationSystem[] systems =
            {
                new RuntimeEnvironmentSystem()
            };

            return new ApplicationLifecycle(systems);
        }
    }
}

using ProjectHelix.Core;
using UnityEngine;

namespace ProjectHelix.Infrastructure
{
    public sealed class RuntimeEnvironmentSystem : IApplicationSystem
    {
        private static readonly SystemId RuntimeEnvironmentId = new SystemId("runtime.environment");

        public SystemId Id => RuntimeEnvironmentId;

        public string UnityVersion { get; private set; }

        public RuntimePlatform Platform { get; private set; }

        public string ApplicationVersion { get; private set; }

        public void Initialize()
        {
            UnityVersion = Application.unityVersion;
            Platform = Application.platform;
            ApplicationVersion = Application.version;
        }

        public void Start()
        {
            Debug.Log($"[Project Helix] Runtime ready: Unity {UnityVersion}, {Platform}, build {ApplicationVersion}.");
        }

        public void Stop()
        {
        }

        public void Dispose()
        {
        }
    }
}

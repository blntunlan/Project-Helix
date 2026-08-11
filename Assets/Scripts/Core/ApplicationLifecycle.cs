using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectHelix.Core
{
    public enum ApplicationLifecycleState
    {
        Created,
        Initialized,
        Running,
        Stopped,
        Disposed
    }

    public sealed class ApplicationLifecycle : IDisposable
    {
        private readonly IReadOnlyList<IApplicationSystem> systems;

        public ApplicationLifecycle(IEnumerable<IApplicationSystem> systems)
        {
            if (systems == null)
            {
                throw new ArgumentNullException(nameof(systems));
            }

            this.systems = systems.ToArray();
            if (this.systems.Any(system => system == null))
            {
                throw new ArgumentException("System collection cannot contain null entries.", nameof(systems));
            }

            var ids = new HashSet<SystemId>();
            foreach (var system in this.systems)
            {
                if (!ids.Add(system.Id))
                {
                    throw new ArgumentException($"Duplicate system ID: {system.Id}", nameof(systems));
                }
            }
        }

        public ApplicationLifecycleState State { get; private set; } = ApplicationLifecycleState.Created;

        public void Initialize()
        {
            RequireState(ApplicationLifecycleState.Created);
            foreach (var system in systems)
            {
                system.Initialize();
            }

            State = ApplicationLifecycleState.Initialized;
        }

        public void Start()
        {
            if (State != ApplicationLifecycleState.Initialized && State != ApplicationLifecycleState.Stopped)
            {
                throw new InvalidOperationException($"Cannot start application from {State}.");
            }

            foreach (var system in systems)
            {
                system.Start();
            }

            State = ApplicationLifecycleState.Running;
        }

        public void Stop()
        {
            if (State != ApplicationLifecycleState.Running)
            {
                return;
            }

            for (var index = systems.Count - 1; index >= 0; index--)
            {
                systems[index].Stop();
            }

            State = ApplicationLifecycleState.Stopped;
        }

        public void Dispose()
        {
            if (State == ApplicationLifecycleState.Disposed)
            {
                return;
            }

            Stop();
            for (var index = systems.Count - 1; index >= 0; index--)
            {
                systems[index].Dispose();
            }

            State = ApplicationLifecycleState.Disposed;
        }

        private void RequireState(ApplicationLifecycleState requiredState)
        {
            if (State != requiredState)
            {
                throw new InvalidOperationException($"Expected {requiredState}, but application is {State}.");
            }
        }
    }
}

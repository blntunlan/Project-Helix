using System;
using System.Collections.Generic;
using NUnit.Framework;
using ProjectHelix.Core;

namespace ProjectHelix.Tests.EditMode
{
    public sealed class ApplicationLifecycleTests
    {
        [Test]
        public void Constructor_DuplicateSystemId_Throws()
        {
            var systems = new[]
            {
                new RecordingSystem("duplicate", new List<string>()),
                new RecordingSystem("duplicate", new List<string>())
            };

            Assert.Throws<ArgumentException>(() => new ApplicationLifecycle(systems));
        }

        [Test]
        public void Lifecycle_RunAndDispose_UsesForwardStartAndReverseShutdownOrder()
        {
            var calls = new List<string>();
            var lifecycle = new ApplicationLifecycle(new IApplicationSystem[]
            {
                new RecordingSystem("A", calls),
                new RecordingSystem("B", calls)
            });

            lifecycle.Initialize();
            lifecycle.Start();
            lifecycle.Stop();
            lifecycle.Dispose();

            CollectionAssert.AreEqual(
                new[]
                {
                    "A.Initialize", "B.Initialize",
                    "A.Start", "B.Start",
                    "B.Stop", "A.Stop",
                    "B.Dispose", "A.Dispose"
                },
                calls);
            Assert.AreEqual(ApplicationLifecycleState.Disposed, lifecycle.State);
        }

        [Test]
        public void Initialize_WhenAlreadyInitialized_Throws()
        {
            var lifecycle = new ApplicationLifecycle(Array.Empty<IApplicationSystem>());
            lifecycle.Initialize();

            Assert.Throws<InvalidOperationException>(() => lifecycle.Initialize());
        }

        [Test]
        public void SystemId_TrimsInputAndUsesOrdinalEquality()
        {
            var first = new SystemId("  Power  ");
            var second = new SystemId("Power");

            Assert.AreEqual("Power", first.Value);
            Assert.AreEqual(first, second);
            Assert.AreNotEqual(first, new SystemId("power"));
        }

        private sealed class RecordingSystem : IApplicationSystem
        {
            private readonly List<string> calls;

            public RecordingSystem(string id, List<string> calls)
            {
                Id = new SystemId(id);
                this.calls = calls;
            }

            public SystemId Id { get; }

            public void Initialize()
            {
                calls.Add($"{Id}.Initialize");
            }

            public void Start()
            {
                calls.Add($"{Id}.Start");
            }

            public void Stop()
            {
                calls.Add($"{Id}.Stop");
            }

            public void Dispose()
            {
                calls.Add($"{Id}.Dispose");
            }
        }
    }
}

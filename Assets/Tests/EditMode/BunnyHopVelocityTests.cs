using NUnit.Framework;
using ProjectHelix.Gameplay;
using UnityEngine;

namespace ProjectHelix.Tests.EditMode
{
    public sealed class BunnyHopVelocityTests
    {
        [Test]
        public void ResolveGrounded_JumpingWithExtraSpeed_PreservesMomentum()
        {
            var currentVelocity = new Vector3(0f, 0f, 7.5f);
            var desiredVelocity = new Vector3(0f, 0f, 5f);

            var result = BunnyHopVelocity.ResolveGrounded(currentVelocity, desiredVelocity, 0.5f, true);

            Assert.AreEqual(currentVelocity, result);
        }

        [Test]
        public void ResolveGrounded_RemainingGrounded_AppliesNormalAcceleration()
        {
            var currentVelocity = new Vector3(0f, 0f, 7.5f);
            var desiredVelocity = new Vector3(0f, 0f, 5f);

            var result = BunnyHopVelocity.ResolveGrounded(currentVelocity, desiredVelocity, 0.5f, false);

            Assert.AreEqual(new Vector3(0f, 0f, 7f), result);
        }

        [Test]
        public void ResolveGrounded_JumpingBelowDesiredSpeed_StillAccelerates()
        {
            var currentVelocity = new Vector3(0f, 0f, 3f);
            var desiredVelocity = new Vector3(0f, 0f, 5f);

            var result = BunnyHopVelocity.ResolveGrounded(currentVelocity, desiredVelocity, 0.5f, true);

            Assert.AreEqual(new Vector3(0f, 0f, 3.5f), result);
        }
    }
}

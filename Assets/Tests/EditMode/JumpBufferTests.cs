using NUnit.Framework;
using ProjectHelix.Gameplay;

namespace ProjectHelix.Tests.EditMode
{
    public sealed class JumpBufferTests
    {
        [Test]
        public void TryConsume_ZeroDurationAndGroundedSameFrame_ConsumesQueuedJump()
        {
            var jumpBuffer = new JumpBuffer(0f);
            jumpBuffer.Queue();

            Assert.IsTrue(jumpBuffer.TryConsume(true));
        }

        [Test]
        public void TryConsume_AirborneThenGroundedWithinDuration_ConsumesQueuedJump()
        {
            var jumpBuffer = new JumpBuffer(0.12f);

            jumpBuffer.Queue();
            Assert.IsFalse(jumpBuffer.TryConsume(false));
            jumpBuffer.Tick(0.08f);

            Assert.IsTrue(jumpBuffer.TryConsume(true));
            Assert.IsFalse(jumpBuffer.IsQueued);
        }

        [Test]
        public void TryConsume_HeldJumpRefreshesQueueUntilLanding_ConsumesQueuedJump()
        {
            var jumpBuffer = new JumpBuffer(0.12f);

            jumpBuffer.Queue();
            jumpBuffer.Tick(0.1f);
            jumpBuffer.Queue();
            jumpBuffer.Tick(0.1f);

            Assert.IsTrue(jumpBuffer.TryConsume(true));
        }

        [Test]
        public void TryConsume_QueuedJumpExpired_DoesNotConsume()
        {
            var jumpBuffer = new JumpBuffer(0.12f);

            jumpBuffer.Queue();
            jumpBuffer.Tick(0.13f);

            Assert.IsFalse(jumpBuffer.TryConsume(true));
        }

        [Test]
        public void TryConsume_QueuedJumpConsumed_CannotConsumeTwice()
        {
            var jumpBuffer = new JumpBuffer(0.12f);
            jumpBuffer.Queue();

            Assert.IsTrue(jumpBuffer.TryConsume(true));
            Assert.IsFalse(jumpBuffer.TryConsume(true));
        }
    }
}

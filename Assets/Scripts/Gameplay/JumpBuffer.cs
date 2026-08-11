using System;

namespace ProjectHelix.Gameplay
{
    public sealed class JumpBuffer
    {
        private readonly float duration;

        private float remainingTime;
        private bool isQueued;

        public JumpBuffer(float duration)
        {
            if (duration < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(duration));
            }

            this.duration = duration;
        }

        public bool IsQueued => isQueued;

        public void Queue()
        {
            remainingTime = duration;
            isQueued = true;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            if (!isQueued)
            {
                return;
            }

            if (remainingTime > deltaTime)
            {
                remainingTime -= deltaTime;
                return;
            }

            remainingTime = 0f;
            isQueued = false;
        }

        public bool TryConsume(bool isGrounded)
        {
            if (!isGrounded || !IsQueued)
            {
                return false;
            }

            remainingTime = 0f;
            isQueued = false;
            return true;
        }
    }
}

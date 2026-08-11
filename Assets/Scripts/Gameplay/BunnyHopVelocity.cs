using System;
using UnityEngine;

namespace ProjectHelix.Gameplay
{
    public static class BunnyHopVelocity
    {
        public static Vector3 ResolveGrounded(
            Vector3 currentVelocity,
            Vector3 desiredVelocity,
            float maximumDelta,
            bool preserveMomentum)
        {
            if (maximumDelta < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumDelta));
            }

            if (preserveMomentum && currentVelocity.sqrMagnitude > desiredVelocity.sqrMagnitude)
            {
                return currentVelocity;
            }

            return Vector3.MoveTowards(currentVelocity, desiredVelocity, maximumDelta);
        }
    }
}

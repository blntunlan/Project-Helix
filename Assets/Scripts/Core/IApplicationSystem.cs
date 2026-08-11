using System;

namespace ProjectHelix.Core
{
    public interface IApplicationSystem : IDisposable
    {
        SystemId Id { get; }

        void Initialize();

        void Start();

        void Stop();
    }
}

using System;

namespace ProjectHelix.Core
{
    public readonly struct SystemId : IEquatable<SystemId>
    {
        public SystemId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("System ID cannot be empty.", nameof(value));
            }

            Value = value.Trim();
        }

        public string Value { get; }

        public bool Equals(SystemId other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is SystemId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        public override string ToString()
        {
            return Value ?? string.Empty;
        }
    }
}

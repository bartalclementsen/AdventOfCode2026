using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026;

/// <summary>
/// A puzzle answer. Converts implicitly from the usual answer types so a solver can just
/// <c>return count;</c>, and tests can compare with <c>Assert.Equal("42", result)</c> or <c>Assert.Equal(42, result)</c>.
/// </summary>
[DebuggerDisplay("{Value}")]
public readonly record struct Answer(string Value)
{
    public static implicit operator Answer(string value) => new(value);

    public static implicit operator Answer(char value) => new(value.ToString());

    public static implicit operator Answer(int value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(uint value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(long value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(ulong value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(Int128 value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(UInt128 value) => new(value.ToString(CultureInfo.InvariantCulture));

    public static implicit operator Answer(BigInteger value) => new(value.ToString(CultureInfo.InvariantCulture));

    /// <summary>For anything else (e.g. a double or a custom type with a sensible ToString).</summary>
    public static Answer From(object? value)
    {
        return new(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
    }

    public override string ToString()
    {
        return Value ?? string.Empty;
    }
}

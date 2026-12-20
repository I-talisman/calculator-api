using Calculator.Contracts;

namespace Calculator.Core;

/// <summary>Реалізація операції віднімання.</summary>
public sealed class Subtraction : ISubtraction
{
    /// <inheritdoc />
    public double Subtract(double minuend, double subtrahend) => minuend - subtrahend;
}

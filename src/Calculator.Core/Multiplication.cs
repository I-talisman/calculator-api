using Calculator.Contracts;

namespace Calculator.Core;

/// <summary>Реалізація операції множення.</summary>
public sealed class Multiplication : IMultiplication
{
    /// <inheritdoc />
    public double Multiply(double a, double b) => a * b;
}

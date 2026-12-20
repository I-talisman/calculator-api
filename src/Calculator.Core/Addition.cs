using Calculator.Contracts;

namespace Calculator.Core;

/// <summary>Реалізація операції додавання.</summary>
public sealed class Addition : IAddition
{
    /// <inheritdoc />
    public double Add(double a, double b) => a + b;
}

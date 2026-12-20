using Calculator.Contracts;

namespace Calculator.Core;

/// <summary>
/// Звичайний калькулятор. Власної арифметики не містить: кожну операцію
/// делегує окремій реалізації відповідного інтерфейсу.
/// </summary>
public sealed class BasicCalculator : IBasicCalculator
{
    private readonly IAddition _addition;
    private readonly ISubtraction _subtraction;
    private readonly IMultiplication _multiplication;
    private readonly IDivision _division;

    /// <summary>Створює калькулятор із переданих реалізацій операцій.</summary>
    public BasicCalculator(
        IAddition addition,
        ISubtraction subtraction,
        IMultiplication multiplication,
        IDivision division)
    {
        ArgumentNullException.ThrowIfNull(addition);
        ArgumentNullException.ThrowIfNull(subtraction);
        ArgumentNullException.ThrowIfNull(multiplication);
        ArgumentNullException.ThrowIfNull(division);

        _addition = addition;
        _subtraction = subtraction;
        _multiplication = multiplication;
        _division = division;
    }

    /// <inheritdoc />
    public double Add(double a, double b) => _addition.Add(a, b);

    /// <inheritdoc />
    public double Subtract(double minuend, double subtrahend) => _subtraction.Subtract(minuend, subtrahend);

    /// <inheritdoc />
    public double Multiply(double a, double b) => _multiplication.Multiply(a, b);

    /// <inheritdoc />
    public double Divide(double dividend, double divisor) => _division.Divide(dividend, divisor);
}

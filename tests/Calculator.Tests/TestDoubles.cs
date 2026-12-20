using Calculator.Contracts;
using Calculator.Core;
using Calculator.Engineering;

namespace Calculator.Tests;

/// <summary>Фабрика калькуляторів зі справжніми реалізаціями всіх інтерфейсів.</summary>
internal static class Calculators
{
    public static BasicCalculator CreateBasic() =>
        new(new Addition(), new Subtraction(), new Multiplication(), new Division());

    public static EngineeringCalculator CreateEngineering() => new(CreateBasic());
}

/// <summary>
/// «Шпигун»: запам'ятовує виклики операцій і повертає наперед задане значення.
/// Дає змогу перевірити, що калькулятор справді звертається до переданих йому реалізацій.
/// </summary>
internal sealed class OperationSpy(double result) : IBasicCalculator
{
    public List<string> Calls { get; } = [];

    public double Add(double a, double b) => Record($"Add({a}, {b})");

    public double Subtract(double minuend, double subtrahend) => Record($"Subtract({minuend}, {subtrahend})");

    public double Multiply(double a, double b) => Record($"Multiply({a}, {b})");

    public double Divide(double dividend, double divisor) => Record($"Divide({dividend}, {divisor})");

    private double Record(string call)
    {
        Calls.Add(call);
        return result;
    }
}

/// <summary>Обгортка над справжнім калькулятором, що рахує виклики множення.</summary>
internal sealed class CountingCalculator(IBasicCalculator inner) : IBasicCalculator
{
    public int MultiplyCalls { get; private set; }

    public double Add(double a, double b) => inner.Add(a, b);

    public double Subtract(double minuend, double subtrahend) => inner.Subtract(minuend, subtrahend);

    public double Divide(double dividend, double divisor) => inner.Divide(dividend, divisor);

    public double Multiply(double a, double b)
    {
        MultiplyCalls++;
        return inner.Multiply(a, b);
    }
}

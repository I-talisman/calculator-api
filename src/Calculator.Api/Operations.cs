using Calculator.Contracts;

namespace Calculator.Api;

/// <summary>Операції, доступні через HTTP: назва в адресі запиту → метод калькулятора.</summary>
public sealed class Operations
{
    private readonly Dictionary<string, Func<double, double, double>> _binary;
    private readonly Dictionary<string, Func<double, double>> _unary;

    /// <summary>Створює перелік операцій поверх інженерного калькулятора.</summary>
    public Operations(IEngineeringCalculator calculator)
    {
        _binary = new()
        {
            ["add"] = calculator.Add,
            ["subtract"] = calculator.Subtract,
            ["multiply"] = calculator.Multiply,
            ["divide"] = calculator.Divide,
            ["power"] = calculator.Power,
            ["percent"] = (a, b) => calculator.Divide(calculator.Multiply(a, b), 100), // b відсотків від a
        };

        _unary = new()
        {
            ["sqrt"] = calculator.SquareRoot,
            ["sin"] = calculator.Sin,
            ["cos"] = calculator.Cos,
            ["tan"] = calculator.Tan,
            ["lg"] = calculator.Log10,
            ["ln"] = calculator.Ln,
            ["factorial"] = x => calculator.Factorial(ToInteger(x)),
        };
    }

    /// <summary>Назви всіх операцій.</summary>
    public IEnumerable<string> Names => [.. _binary.Keys, .. _unary.Keys];

    /// <summary>Обчислює операцію. Якщо такої операції немає, повертає null.</summary>
    /// <exception cref="ArgumentException">Операнд відсутній або недопустимий.</exception>
    /// <exception cref="ArithmeticException">Ділення на нуль або переповнення.</exception>
    public double? Calculate(string name, double a, double? b)
    {
        double result;
        if (_unary.TryGetValue(name, out var unary))
        {
            result = unary(a);
        }
        else if (_binary.TryGetValue(name, out var binary))
        {
            result = binary(a, b ?? throw new ArgumentException("Потрібен другий операнд b."));
        }
        else
        {
            return null;
        }

        // ±∞ і NaN не можна записати в JSON
        return double.IsFinite(result)
            ? result
            : throw new OverflowException("Результат не вміщується в double.");
    }

    private static int ToInteger(double x) =>
        double.IsInteger(x) && Math.Abs(x) <= int.MaxValue
            ? (int)x
            : throw new ArgumentException("Факторіал обчислюється лише для цілих чисел.");
}

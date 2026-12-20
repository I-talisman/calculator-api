using Calculator.Contracts;

namespace Calculator.Engineering;

/// <summary>
/// Інженерний калькулятор. Базові операції делегує звичайному калькулятору
/// (<see cref="IBasicCalculator"/>), інженерні функції реалізує сам.
/// </summary>
public sealed class EngineeringCalculator : IEngineeringCalculator
{
    /// <summary>Найбільше n, для якого n! ще вміщується в <see cref="double"/>.</summary>
    public const int MaxFactorialArgument = 170;

    /// <summary>Допуск (у градусах) під час перевірки «особливих» кутів.</summary>
    private const double AngleTolerance = 1e-9;

    private readonly IBasicCalculator _basic;

    /// <summary>Створює інженерний калькулятор поверх звичайного.</summary>
    /// <param name="basic">Реалізація базових операцій.</param>
    public EngineeringCalculator(IBasicCalculator basic)
    {
        ArgumentNullException.ThrowIfNull(basic);
        _basic = basic;
    }

    /// <inheritdoc />
    public double Add(double a, double b) => _basic.Add(a, b);

    /// <inheritdoc />
    public double Subtract(double minuend, double subtrahend) => _basic.Subtract(minuend, subtrahend);

    /// <inheritdoc />
    public double Multiply(double a, double b) => _basic.Multiply(a, b);

    /// <inheritdoc />
    public double Divide(double dividend, double divisor) => _basic.Divide(dividend, divisor);

    /// <inheritdoc />
    public double Power(double x, double exponent)
    {
        // Math.Pow(0, -1) повертає +∞, але 0^(−n) = 1 / 0^n — це ділення на нуль.
        if (x == 0 && exponent < 0)
        {
            throw new DivideByZeroException("Нуль не можна підносити до від'ємного степеня.");
        }

        double result = Math.Pow(x, exponent);
        if (double.IsNaN(result))
        {
            throw new ArgumentOutOfRangeException(nameof(x), x,
                $"Вираз {x}^{exponent} не визначений у дійсних числах.");
        }

        return result;
    }

    /// <inheritdoc />
    public double SquareRoot(double x)
    {
        if (x < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(x), x,
                "Квадратний корінь з від'ємного числа не визначений.");
        }

        return Math.Sqrt(x);
    }

    /// <inheritdoc />
    public double Sin(double degrees)
    {
        // sin(180°·k) = 0, але Math.Sin(Math.PI) ≈ 1.2E-16 через неточне значення π у double.
        if (IsMultipleOf(degrees, 180))
        {
            return 0;
        }

        return Math.Sin(ToRadians(degrees));
    }

    /// <inheritdoc />
    public double Cos(double degrees)
    {
        // cos(90° + 180°·k) = 0, але Math.Cos(Math.PI / 2) ≈ 6.1E-17.
        if (IsMultipleOf(degrees - 90, 180))
        {
            return 0;
        }

        return Math.Cos(ToRadians(degrees));
    }

    /// <inheritdoc />
    public double Tan(double degrees)
    {
        // Math.Tan(Math.PI / 2) повертає ≈ 1.6E+16 замість помилки,
        // тому кути, де тангенс не визначений, перевіряємо явно.
        if (IsMultipleOf(degrees - 90, 180))
        {
            throw new ArgumentOutOfRangeException(nameof(degrees), degrees,
                "Тангенс не визначений для кутів 90° + 180°·k.");
        }

        if (IsMultipleOf(degrees, 180))
        {
            return 0;
        }

        return Math.Tan(ToRadians(degrees));
    }

    /// <inheritdoc />
    public double Log10(double x)
    {
        EnsurePositive(x);
        return Math.Log10(x);
    }

    /// <inheritdoc />
    public double Ln(double x)
    {
        EnsurePositive(x);
        return Math.Log(x);
    }

    /// <inheritdoc />
    public double Factorial(int n)
    {
        if (n < 0 || n > MaxFactorialArgument)
        {
            throw new ArgumentOutOfRangeException(nameof(n), n,
                $"Факторіал обчислюється для цілих чисел від 0 до {MaxFactorialArgument}.");
        }

        // Множення виконує реалізація IMultiplication, отримана через IBasicCalculator.
        double result = 1;
        for (int i = 2; i <= n; i++)
        {
            result = _basic.Multiply(result, i);
        }

        return result;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    private static bool IsMultipleOf(double value, double step) =>
        Math.Abs(Math.IEEERemainder(value, step)) < AngleTolerance;

    private static void EnsurePositive(double x)
    {
        if (x <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(x), x,
                "Логарифм визначений лише для додатних чисел.");
        }
    }
}

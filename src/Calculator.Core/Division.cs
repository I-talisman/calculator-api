using Calculator.Contracts;

namespace Calculator.Core;

/// <summary>Реалізація операції ділення.</summary>
public sealed class Division : IDivision
{
    /// <inheritdoc />
    /// <exception cref="DivideByZeroException">Дільник дорівнює нулю.</exception>
    public double Divide(double dividend, double divisor)
    {
        // Для double ділення на нуль не кидає виняток, а дає ±∞ або NaN,
        // тому вимогу контракту IDivision перевіряємо явно.
        if (divisor == 0)
        {
            throw new DivideByZeroException("Ділення на нуль неможливе.");
        }

        return dividend / divisor;
    }
}

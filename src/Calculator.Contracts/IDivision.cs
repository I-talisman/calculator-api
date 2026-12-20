namespace Calculator.Contracts;

/// <summary>
/// Операція ділення.
/// </summary>
public interface IDivision
{
    /// <summary>Обчислює частку <paramref name="dividend"/> ÷ <paramref name="divisor"/>.</summary>
    /// <param name="dividend">Ділене.</param>
    /// <param name="divisor">Дільник.</param>
    /// <returns>Частка.</returns>
    /// <exception cref="DivideByZeroException">Дільник дорівнює нулю.</exception>
    double Divide(double dividend, double divisor);
}

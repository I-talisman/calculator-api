namespace Calculator.Contracts;

/// <summary>
/// Інженерний калькулятор: базові операції, степінь і корінь,
/// тригонометричні функції, логарифми та факторіал.
/// </summary>
/// <remarks>Кути для тригонометричних функцій задаються в градусах.</remarks>
public interface IEngineeringCalculator : IBasicCalculator
{
    /// <summary>Підносить <paramref name="x"/> до степеня <paramref name="exponent"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Результат не визначений у дійсних числах, наприклад (−8)^0,5.
    /// </exception>
    /// <exception cref="DivideByZeroException">
    /// <paramref name="x"/> = 0, а <paramref name="exponent"/> &lt; 0 (0^(−n) = 1 / 0^n).
    /// </exception>
    double Power(double x, double exponent);

    /// <summary>Обчислює квадратний корінь √<paramref name="x"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="x"/> &lt; 0.</exception>
    double SquareRoot(double x);

    /// <summary>Синус кута, заданого в градусах.</summary>
    /// <remarks>Для кутів 180°·k повертає точно 0.</remarks>
    double Sin(double degrees);

    /// <summary>Косинус кута, заданого в градусах.</summary>
    /// <remarks>Для кутів 90° + 180°·k повертає точно 0.</remarks>
    double Cos(double degrees);

    /// <summary>Тангенс кута, заданого в градусах.</summary>
    /// <remarks>Для кутів 180°·k повертає точно 0.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Тангенс не визначений: кут дорівнює 90° + 180°·k.
    /// </exception>
    double Tan(double degrees);

    /// <summary>Десятковий логарифм lg <paramref name="x"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="x"/> ≤ 0.</exception>
    double Log10(double x);

    /// <summary>Натуральний логарифм ln <paramref name="x"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="x"/> ≤ 0.</exception>
    double Ln(double x);

    /// <summary>Факторіал n! цілого числа.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="n"/> &lt; 0 або <paramref name="n"/> &gt; 170 (результат не вміщується в double).
    /// </exception>
    double Factorial(int n);
}

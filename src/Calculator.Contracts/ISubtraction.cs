namespace Calculator.Contracts;

/// <summary>
/// Операція віднімання.
/// </summary>
public interface ISubtraction
{
    /// <summary>Обчислює різницю <paramref name="minuend"/> − <paramref name="subtrahend"/>.</summary>
    /// <param name="minuend">Зменшуване.</param>
    /// <param name="subtrahend">Від'ємник.</param>
    /// <returns>Різниця.</returns>
    double Subtract(double minuend, double subtrahend);
}

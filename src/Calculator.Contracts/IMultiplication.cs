namespace Calculator.Contracts;

/// <summary>
/// Операція множення.
/// </summary>
public interface IMultiplication
{
    /// <summary>Обчислює добуток <paramref name="a"/> × <paramref name="b"/>.</summary>
    /// <param name="a">Перший множник.</param>
    /// <param name="b">Другий множник.</param>
    /// <returns>Добуток.</returns>
    double Multiply(double a, double b);
}

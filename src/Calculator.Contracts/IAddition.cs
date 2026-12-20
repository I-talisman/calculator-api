namespace Calculator.Contracts;

/// <summary>
/// Операція додавання.
/// </summary>
public interface IAddition
{
    /// <summary>Обчислює суму <paramref name="a"/> + <paramref name="b"/>.</summary>
    /// <param name="a">Перший доданок.</param>
    /// <param name="b">Другий доданок.</param>
    /// <returns>Сума.</returns>
    double Add(double a, double b);
}

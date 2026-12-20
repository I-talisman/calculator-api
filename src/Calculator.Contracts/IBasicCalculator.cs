namespace Calculator.Contracts;

/// <summary>
/// Звичайний калькулятор: чотири базові арифметичні операції.
/// </summary>
/// <remarks>
/// Кожна операція описана окремим інтерфейсом (принцип розділення інтерфейсів),
/// тому її можна реалізувати, замінити й протестувати незалежно від інших.
/// </remarks>
public interface IBasicCalculator : IAddition, ISubtraction, IMultiplication, IDivision
{
}

using Calculator.Core;

namespace Calculator.Tests;

/// <summary>Модульні тести окремих реалізацій базових операцій.</summary>
public class BasicOperationsTests
{
    private const int Precision = 10;

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-2, -3, -5)]
    [InlineData(2.5, -0.5, 2)]
    [InlineData(0.1, 0.2, 0.3)]
    public void Addition_ReturnsSum(double a, double b, double expected) =>
        Assert.Equal(expected, new Addition().Add(a, b), Precision);

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(4, 10, -6)]
    [InlineData(-1.5, -1.5, 0)]
    public void Subtraction_ReturnsDifference(double minuend, double subtrahend, double expected) =>
        Assert.Equal(expected, new Subtraction().Subtract(minuend, subtrahend), Precision);

    [Theory]
    [InlineData(6, 7, 42)]
    [InlineData(-3, 4, -12)]
    [InlineData(1e10, 0, 0)]
    [InlineData(0.5, 0.5, 0.25)]
    public void Multiplication_ReturnsProduct(double a, double b, double expected) =>
        Assert.Equal(expected, new Multiplication().Multiply(a, b), Precision);

    [Theory]
    [InlineData(10, 4, 2.5)]
    [InlineData(-9, 3, -3)]
    [InlineData(0, 5, 0)]
    [InlineData(1, 3, 0.3333333333)]
    public void Division_ReturnsQuotient(double dividend, double divisor, double expected) =>
        Assert.Equal(expected, new Division().Divide(dividend, divisor), Precision);

    // Контракт IDivision: ділення на нуль — помилка, а не ±∞ чи NaN.
    [Theory]
    [InlineData(10)]
    [InlineData(-10)]
    [InlineData(0)]
    public void Division_ByZero_ThrowsDivideByZeroException(double dividend) =>
        Assert.Throws<DivideByZeroException>(() => new Division().Divide(dividend, 0));
}

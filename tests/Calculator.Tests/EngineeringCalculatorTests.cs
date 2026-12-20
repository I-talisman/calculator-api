using Calculator.Engineering;

namespace Calculator.Tests;

/// <summary>Тести інженерного калькулятора та його взаємодії зі звичайним.</summary>
public class EngineeringCalculatorTests
{
    private const int Precision = 10;
    private readonly EngineeringCalculator _calculator = Calculators.CreateEngineering();

    [Fact]
    public void BasicOperations_AreDelegatedToBasicCalculator()
    {
        var spy = new OperationSpy(42);
        var calculator = new EngineeringCalculator(spy);

        Assert.Equal(42, calculator.Add(1, 2));
        Assert.Equal(42, calculator.Subtract(3, 4));
        Assert.Equal(42, calculator.Multiply(5, 6));
        Assert.Equal(42, calculator.Divide(7, 8));
        Assert.Equal(new[] { "Add(1, 2)", "Subtract(3, 4)", "Multiply(5, 6)", "Divide(7, 8)" }, spy.Calls);
    }

    [Fact]
    public void Factorial_UsesMultiplicationOfBasicCalculator()
    {
        var counting = new CountingCalculator(Calculators.CreateBasic());
        var calculator = new EngineeringCalculator(counting);

        Assert.Equal(120, calculator.Factorial(5));
        Assert.Equal(4, counting.MultiplyCalls); // 1·2·3·4·5 — чотири множення
    }

    [Fact]
    public void Constructor_WithoutBasicCalculator_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new EngineeringCalculator(null!));

    [Theory]
    [InlineData(2, 10, 1024)]
    [InlineData(2, -1, 0.5)]
    [InlineData(9, 0.5, 3)]
    [InlineData(-2, 3, -8)]
    [InlineData(0, 0, 1)]
    public void Power_ReturnsResult(double x, double exponent, double expected) =>
        Assert.Equal(expected, _calculator.Power(x, exponent), Precision);

    [Fact]
    public void Power_UndefinedInRealNumbers_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Power(-8, 0.5));

    // Дефект v1.0.0 (#22): 0^(−1) повертав +∞ замість помилки ділення на нуль.
    [Theory]
    [InlineData(0, -1)]
    [InlineData(0, -0.5)]
    public void Power_ZeroToNegativeExponent_ThrowsDivideByZero(double x, double exponent) =>
        Assert.Throws<DivideByZeroException>(() => _calculator.Power(x, exponent));

    [Theory]
    [InlineData(16, 4)]
    [InlineData(2, 1.4142135624)]
    [InlineData(0, 0)]
    public void SquareRoot_ReturnsRoot(double x, double expected) =>
        Assert.Equal(expected, _calculator.SquareRoot(x), Precision);

    [Fact]
    public void SquareRoot_OfNegative_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.SquareRoot(-1));

    [Theory]
    [InlineData(30, 0.5)]
    [InlineData(90, 1)]
    [InlineData(270, -1)]
    [InlineData(-30, -0.5)]
    public void Sin_ReturnsValue(double degrees, double expected) =>
        Assert.Equal(expected, _calculator.Sin(degrees), Precision);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(60, 0.5)]
    [InlineData(180, -1)]
    public void Cos_ReturnsValue(double degrees, double expected) =>
        Assert.Equal(expected, _calculator.Cos(degrees), Precision);

    [Theory]
    [InlineData(45, 1)]
    [InlineData(135, -1)]
    [InlineData(-45, -1)]
    public void Tan_ReturnsValue(double degrees, double expected) =>
        Assert.Equal(expected, _calculator.Tan(degrees), Precision);

    // Контракт IEngineeringCalculator: на «особливих» кутах результат — точний нуль.
    [Theory]
    [InlineData(0)]
    [InlineData(180)]
    [InlineData(-360)]
    public void Sin_AtMultipleOf180_IsExactlyZero(double degrees) =>
        Assert.Equal(0.0, _calculator.Sin(degrees));

    [Theory]
    [InlineData(90)]
    [InlineData(270)]
    public void Cos_At90Plus180k_IsExactlyZero(double degrees) =>
        Assert.Equal(0.0, _calculator.Cos(degrees));

    [Theory]
    [InlineData(0)]
    [InlineData(180)]
    public void Tan_AtMultipleOf180_IsExactlyZero(double degrees) =>
        Assert.Equal(0.0, _calculator.Tan(degrees));

    [Theory]
    [InlineData(90)]
    [InlineData(270)]
    [InlineData(-90)]
    public void Tan_Undefined_Throws(double degrees) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Tan(degrees));

    [Theory]
    [InlineData(100, 2)]
    [InlineData(1, 0)]
    [InlineData(0.001, -3)]
    public void Log10_ReturnsValue(double x, double expected) =>
        Assert.Equal(expected, _calculator.Log10(x), Precision);

    [Theory]
    [InlineData(Math.E, 1)]
    [InlineData(1, 0)]
    public void Ln_ReturnsValue(double x, double expected) =>
        Assert.Equal(expected, _calculator.Ln(x), Precision);

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Logarithms_OfNonPositive_Throw(double x)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Log10(x));
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Ln(x));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    [InlineData(10, 3628800)]
    public void Factorial_ReturnsValue(int n, double expected) =>
        Assert.Equal(expected, _calculator.Factorial(n));

    [Fact]
    public void Factorial_OfMaxArgument_IsFinite() =>
        Assert.True(double.IsFinite(_calculator.Factorial(EngineeringCalculator.MaxFactorialArgument)));

    [Theory]
    [InlineData(-1)]
    [InlineData(171)]
    public void Factorial_OutOfRange_Throws(int n) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Factorial(n));
}

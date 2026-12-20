using Calculator.Core;

namespace Calculator.Tests;

/// <summary>Взаємодія BasicCalculator з реалізаціями інтерфейсів операцій.</summary>
public class BasicCalculatorTests
{
    [Fact]
    public void EachOperation_IsDelegatedToItsOwnImplementation()
    {
        var addition = new OperationSpy(1);
        var subtraction = new OperationSpy(2);
        var multiplication = new OperationSpy(3);
        var division = new OperationSpy(4);
        var calculator = new BasicCalculator(addition, subtraction, multiplication, division);

        Assert.Equal(1, calculator.Add(10, 20));
        Assert.Equal(2, calculator.Subtract(10, 20));
        Assert.Equal(3, calculator.Multiply(10, 20));
        Assert.Equal(4, calculator.Divide(10, 20));

        Assert.Equal("Add(10, 20)", Assert.Single(addition.Calls));
        Assert.Equal("Subtract(10, 20)", Assert.Single(subtraction.Calls));
        Assert.Equal("Multiply(10, 20)", Assert.Single(multiplication.Calls));
        Assert.Equal("Divide(10, 20)", Assert.Single(division.Calls));
    }

    [Fact]
    public void Constructor_WithMissingImplementation_Throws()
    {
        var spy = new OperationSpy(0);

        Assert.Throws<ArgumentNullException>(() => new BasicCalculator(null!, spy, spy, spy));
        Assert.Throws<ArgumentNullException>(() => new BasicCalculator(spy, null!, spy, spy));
        Assert.Throws<ArgumentNullException>(() => new BasicCalculator(spy, spy, null!, spy));
        Assert.Throws<ArgumentNullException>(() => new BasicCalculator(spy, spy, spy, null!));
    }

    [Fact]
    public void WithRealOperations_CombinedExpressionIsCorrect()
    {
        var calculator = Calculators.CreateBasic();

        // 3 * 4 + 10 / 5 - 1 = 13
        double result = calculator.Subtract(
            calculator.Add(calculator.Multiply(3, 4), calculator.Divide(10, 5)), 1);

        Assert.Equal(13, result);
    }
}

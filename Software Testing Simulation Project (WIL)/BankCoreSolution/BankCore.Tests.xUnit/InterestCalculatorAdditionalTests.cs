using Xunit;
using BankCore.Core.Services;
using FluentAssertions;

namespace BankCore.Tests.xUnit;

public class InterestCalculatorAdditionalTests
{
    private readonly InterestCalculator _calc = new InterestCalculator();

    [Theory]
    [InlineData(1000.0, 0.12, 12, 12, 126.83)] // monthly compounding for 1 year
    [InlineData(1000.0, 0.05, 6, 12, 25.26)]   // half year, monthly compounding
    public void CompoundInterest_Examples(decimal principalDouble, double rateDouble, int months, int freq, double expected)
    {
        var interest = _calc.CompoundInterest(principalDouble, (decimal)rateDouble, months, freq);
        interest.Should().BeApproximately((decimal)expected, 0.01m);
    }

    [Theory]
    [InlineData(1000.0, 0.05, 30, 4.11)]
    [InlineData(500.0, 0.10, 365, 50.00)]
    public void DailyInterest_Examples(decimal principal, double rate, int days, double expected)
    {
        var interest = _calc.DailyInterest(principal, (decimal)rate, days);
        interest.Should().BeApproximately((decimal)expected, 0.01m);
    }

    [Fact]
    public void EffectiveAnnualRate_Monthly()
    {
        var ear = _calc.EffectiveAnnualRate(0.05m, 12);
        ear.Should().BeApproximately(0.051162m, 0.000001m);
    }

    [Fact]
    public void FutureValue_CompoundAndSimple()
    {
        var fvCompound = _calc.FutureValue(1000m, 0.05m, 12, true);
        fvCompound.Should().BeApproximately(1051.16m, 0.01m);

        var fvSimple = _calc.FutureValue(1000m, 0.05m, 6, false);
        fvSimple.Should().BeApproximately(1025.00m, 0.01m);
    }

    [Theory]
    [InlineData(0, 0.05, 12)]
    [InlineData(1000, -0.01, 12)]
    [InlineData(1000, 0.05, 0)]
    public void SimpleInterest_InvalidInputs_Throw(decimal principal, double rate, int months)
    {
        Assert.Throws<ArgumentException>(() => _calc.SimpleInterest(principal, (decimal)rate, months));
    }
}

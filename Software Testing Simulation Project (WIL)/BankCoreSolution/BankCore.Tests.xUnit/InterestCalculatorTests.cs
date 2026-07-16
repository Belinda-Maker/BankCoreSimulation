using Xunit;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using FluentAssertions;

namespace BankCore.Tests.xUnit;

public class InterestFixture : IDisposable
{
    public InterestCalculator Calculator { get; } = new InterestCalculator();
    public void Dispose() { }
}

public class InterestCalculatorTests : IClassFixture<InterestFixture>
{
    private readonly InterestCalculator _calc;

    public InterestCalculatorTests(InterestFixture f)
    {
        _calc = f.Calculator;
    }

    [Theory]
    [InlineData(1000.0, 0.05, 1, 4.17)]
    [InlineData(2000.0, 0.01, 1, 1.67)]
    [InlineData(500.0, 0.0, 1, 0.00)]
    [InlineData(1500.0, 1.0, 1, 125.00)]
    [InlineData(1000.0, 0.03, 12, 30.00)]
    public void SimpleInterest_InlineData(decimal principal, double rate, int months, double expected)
    {
        var interest = _calc.SimpleInterest(principal, (decimal)rate, months);
        // use FluentAssertions for readable assertions
        interest.Should().BeApproximately((decimal)expected, 0.01m);
    }

    public static IEnumerable<object[]> MemberDataCases()
    {
        yield return new object[] { 100m, 0.05, 1, 0.42m };
        yield return new object[] { 250m, 0.02, 2, 0.83m };
    }

    [Theory]
    [MemberData(nameof(MemberDataCases))]
    public void SimpleInterest_MemberData(decimal p, double r, int months, decimal expected)
    {
        var res = _calc.SimpleInterest(p, (decimal)r, months);
        Assert.Equal(expected, res);
    }
}

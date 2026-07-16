using BankCore.Core.Services;
using FluentAssertions;
using Xunit;

namespace BankCore.Tests.xUnit
{
    public class ValidationLibraryTests
    {
        private readonly ValidationService _validator;

        public ValidationLibraryTests()
        {
            _validator = new ValidationService();
        }

        [Fact]
        public void ValidateAmount_0_01_ReturnsTrue()
        {
            decimal amount = 0.01m;
            bool result = _validator.ValidateAmount(amount);
            result.Should().BeTrue(); // FluentAssertions
        }

        [Fact]
        public void ValidateAmount_0_00_ReturnsFalse()
        {
            decimal amount = 0.00m;
            bool result = _validator.ValidateAmount(amount);
            result.Should().BeFalse();
        }
    }
}


using BankCore.Core.Services;
using NUnit.Framework;

namespace BankCore.Tests.NUnit
{
    public class ValidationLibraryTests
    {
        private ValidationService _validator = null!;

        [SetUp]
        public void Setup() => _validator = new ValidationService();

        [Test]
        public void ValidateAmount_0_01_ReturnsTrue()
        {
            decimal amount = 0.01m;
            bool result = _validator.IsValidAmount(amount);
            Assert.That(result, Is.True);
        }

        [Test]
        public void ValidateAmount_0_00_ReturnsFalse()
        {
            decimal amount = 0.00m;
            bool result = _validator.IsValidAmount(amount);
            Assert.That(result, Is.False);
        }
    }
}


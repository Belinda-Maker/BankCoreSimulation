using Xunit;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.xUnit
{
    public class TransactionServiceTests
    {
        [Fact]
        public void Withdraw_ShouldCallUpdate()
        {
            // Arrange - fake repositories and services
            var mockAccountRepo = new Mock<IAccountRepository>();
            var mockTxnRepo = new Mock<ITransactionRepository>();
            var mockValidator = new Mock<IValidationService>();
            var mockAudit = new Mock<IAuditService>();

            var acc = new Account { Id = 1, Balance = 1000m, Status = AccountStatus.Active, DailyWithdrawalLimit = 5000m, DailyWithdrawnToday = 0m };
            mockAccountRepo.Setup(r => r.GetById(1)).Returns(acc);

            var service = new TransactionService(mockAccountRepo.Object, mockTxnRepo.Object, mockValidator.Object, mockAudit.Object);

            // Act
            var result = service.Withdraw(1, 100m, "unit test", "tester");

            // Assert - Update should have been called on account repository
            mockAccountRepo.Verify(r => r.Update(It.IsAny<Account>()), Times.Once);
            Assert.True(result.IsSuccess);
        }
    }
}

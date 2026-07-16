using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest
{
    [TestClass]
    public class TransactionServiceTests
    {
        [TestMethod]
        public void Withdraw_ShouldCallUpdate()
        {
            // Arrange
            var mockAccountRepo = new Mock<IAccountRepository>();
            var mockTxnRepo = new Mock<ITransactionRepository>();
            var mockValidator = new Mock<IValidationService>();
            var mockAudit = new Mock<IAuditService>();

            var acc = new Account { Id = 1, Balance = 1000m, Status = AccountStatus.Active, DailyWithdrawalLimit = 5000m, DailyWithdrawnToday = 0m };
            mockAccountRepo.Setup(r => r.GetById(1)).Returns(acc);

            var service = new TransactionService(mockAccountRepo.Object, mockTxnRepo.Object, mockValidator.Object, mockAudit.Object);

            // Act
            var result = service.Withdraw(1, 100m, "unit test", "tester");

            // Assert
            mockAccountRepo.Verify(r => r.Update(It.IsAny<Account>()), Times.Once);
            Assert.IsTrue(result.IsSuccess);
        }
    }
}


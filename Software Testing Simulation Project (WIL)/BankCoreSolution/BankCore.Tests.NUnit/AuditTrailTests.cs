using NUnit.Framework;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using BankCore.Core.Services;
using System;

namespace BankCore.Tests.NUnit
{
    [TestFixture]
    [Category("Audit")]
    public class AuditTrailTests
    {
        private Mock<IAccountRepository>? _acctRepo;
        private Mock<ITransactionRepository>? _txnRepo;
        private Mock<IAuditService>? _audit;

        [SetUp]
        public void Setup()
        {
            _acctRepo = new Mock<IAccountRepository>();
            _txnRepo = new Mock<ITransactionRepository>();
            _audit = new Mock<IAuditService>();
        }

        [TearDown]
        public void TearDown() { _acctRepo = null; _txnRepo = null; _audit = null; }

        [Test]
        public void Deposit_LogsAudit()
        {
            var acc = new Account { Id = 5, Balance = 100m, Status = AccountStatus.Active, AccountNumber = "ACC5" };
            _acctRepo!.Setup(r => r.GetById(5)).Returns(acc);

            var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.Deposit(5, 50m, "d", "tester");

            Assert.That(res.IsSuccess, Is.True);
            _audit.Verify(a => a.Log("DEPOSIT", "tester", It.Is<string>(s => s.Contains("Deposit of R50.00")), It.IsAny<string>(), true, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void Withdraw_LogsAudit()
        {
            var acc = new Account { Id = 6, Balance = 200m, Status = AccountStatus.Active, AccountNumber = "ACC6" };
            _acctRepo!.Setup(r => r.GetById(6)).Returns(acc);
            var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.Withdraw(6, 20m, "w", "tester");
            Assert.That(res.IsSuccess, Is.True);
            _audit.Verify(a => a.Log("WITHDRAWAL", "tester", It.Is<string>(s => s.Contains("Withdrawal of R20.00")), It.IsAny<string>(), true, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void Transfer_LogsAudit()
        {
            var from = new Account { Id = 7, Balance = 500m, Status = AccountStatus.Active, AccountNumber = "A7" };
            var to = new Account { Id = 8, Balance = 100m, Status = AccountStatus.Active, AccountNumber = "A8" };
            _acctRepo!.Setup(r => r.GetById(7)).Returns(from);
            _acctRepo.Setup(r => r.GetById(8)).Returns(to);
            var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.Transfer(7, 8, 50m, "t", "tester");
            Assert.That(res.IsSuccess, Is.True);
            _audit.Verify(a => a.Log("TRANSFER", "tester", It.Is<string>(s => s.Contains("Transfer of R50.00")), It.IsAny<string>(), true, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void Reversal_LogsAudit()
        {
            var orig = new Transaction { TransactionReference = "X1", AccountId = 9, Type = TransactionType.Deposit, Amount = 25m, Timestamp = DateTime.UtcNow.AddHours(-1), Status = TransactionStatus.Completed };
            _txnRepo!.Setup(r => r.GetByReference("X1")).Returns(orig);
            _acctRepo!.Setup(r => r.GetById(9)).Returns(new Account { Id = 9, Balance = 100m, AccountNumber = "A9", Status = AccountStatus.Active });
            var svc = new TransactionService(_acctRepo.Object, _txnRepo.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.ReverseTransaction("X1", "reason", "tester");
            Assert.That(res.IsSuccess, Is.True);
            _audit.Verify(a => a.Log("REVERSAL", "tester", It.Is<string>(s => s.Contains("reversed")), It.IsAny<string>(), true, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void AuditService_Throws_DoesNotCrash_Service()
        {
            var acc = new Account { Id = 11, Balance = 100m, Status = AccountStatus.Active, AccountNumber = "A11" };
            _acctRepo!.Setup(r => r.GetById(11)).Returns(acc);
            _audit!.Setup(a => a.Log(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Throws(new Exception("audit failed"));

            var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit.Object);
            // Should still return success for deposit even if audit throws (audit is best-effort)
            var res = svc.Deposit(11, 10m, "d", "tester");
            Assert.That(res.IsSuccess, Is.True);
        }
    }
}

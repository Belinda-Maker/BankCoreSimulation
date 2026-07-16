using NUnit.Framework;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;

namespace BankCore.Tests.NUnit
{
    [TestFixture]
    [Category("TransactionEngine")]
    public class ReversalTests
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
        public void ReverseTransaction_WithinWindow_Succeeds()
        {
            var orig = new Transaction
            {
                TransactionReference = "TXN-1",
                AccountId = 1,
                Type = TransactionType.Deposit,
                Amount = 100m,
                Status = TransactionStatus.Completed,
                Timestamp = DateTime.UtcNow.AddHours(-1)
            };

            var acc = new Account { Id = 1, Balance = 200m, Status = AccountStatus.Active };
            _txnRepo!.Setup(r => r.GetByReference("TXN-1")).Returns(orig);
            _acctRepo!.Setup(r => r.GetById(1)).Returns(acc);

            var svc = new TransactionService(_acctRepo.Object, _txnRepo.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.ReverseTransaction("TXN-1", "mistake", "tester");

            Assert.That(res.IsSuccess, Is.True);
            _txnRepo.Verify(r => r.Update(It.Is<Transaction>(t => t.TransactionReference == "TXN-1")), Times.Once);
            _txnRepo.Verify(r => r.Add(It.Is<Transaction>(t => t.Type == TransactionType.Reversal)), Times.Once);
        }

        [Test]
        public void ReverseTransaction_OutsideWindow_Fails()
        {
            var orig = new Transaction
            {
                TransactionReference = "TXN-2",
                AccountId = 2,
                Type = TransactionType.Deposit,
                Amount = 50m,
                Status = TransactionStatus.Completed,
                Timestamp = DateTime.UtcNow.AddHours(-48)
            };

            _txnRepo!.Setup(r => r.GetByReference("TXN-2")).Returns(orig);
            _acctRepo!.Setup(r => r.GetById(2)).Returns(new Account { Id = 2, Balance = 50m, Status = AccountStatus.Active });

            var svc = new TransactionService(_acctRepo.Object, _txnRepo.Object, Mock.Of<IValidationService>(), _audit!.Object);
            var res = svc.ReverseTransaction("TXN-2", "too old", "tester");

            Assert.That(res.IsSuccess, Is.False);
        }
    }
}

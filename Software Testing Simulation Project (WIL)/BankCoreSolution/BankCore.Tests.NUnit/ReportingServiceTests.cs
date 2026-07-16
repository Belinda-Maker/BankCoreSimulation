using NUnit.Framework;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Tests.NUnit
{
    [TestFixture]
    public class ReportingServiceTests
    {
        private Mock<IAccountRepository>? _acctRepo;
        private Mock<ITransactionRepository>? _txnRepo;
        private Mock<IAuditRepository>? _auditRepo;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            _acctRepo = new Mock<IAccountRepository>();
            _txnRepo = new Mock<ITransactionRepository>();
            _auditRepo = new Mock<IAuditRepository>();
        }

        [SetUp]
        public void Setup()
        {
            _acctRepo!.Reset();
            _txnRepo!.Reset();
            _auditRepo!.Reset();
        }

        [Test]
        [Category("Critical")]
        public void GenerateSummaryReport_Returns_CorrectCounts()
        {
            var accounts = new List<Account>
            {
                new Account{Id=1, Status=AccountStatus.Active, Balance=100m},
                new Account{Id=2, Status=AccountStatus.Dormant, Balance=50m},
                new Account{Id=3, Status=AccountStatus.Closed, Balance=0m}
            };

            _acctRepo!.Setup(r => r.GetAll()).Returns(accounts);
            var svc = new ReportingService(_acctRepo.Object, _txnRepo!.Object, _auditRepo!.Object);

            var res = svc.GenerateSummaryReport(DateTime.Today);

            Assert.That(res.IsSuccess, Is.True);
            Assert.That(res.Data, Does.Contain("Total Accounts  : 3"));
            Assert.That(res.Data, Does.Contain("Active          : 1"));
            Assert.That(res.Data, Does.Contain("Dormant         : 1"));
        }

        [Test]
        public void GenerateStatement_InvalidDateRange_Fails()
        {
            var acct = new Account { Id = 5, Status = AccountStatus.Active, AccountNumber = "BC1" };
            _acctRepo!.Setup(r => r.GetById(5)).Returns(acct);
            var svc = new ReportingService(_acctRepo.Object, _txnRepo!.Object, _auditRepo!.Object);

            var res = svc.GenerateStatement(5, DateTime.Today.AddDays(1), DateTime.Today);
            Assert.That(res.IsSuccess, Is.False);
            Assert.That(res.Message, Does.Contain("From date cannot be later"));
        }
    }
}

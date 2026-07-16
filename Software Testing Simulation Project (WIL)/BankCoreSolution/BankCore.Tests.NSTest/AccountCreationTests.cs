using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System.Collections.Generic;

namespace BankCore.Tests.MSTest
{
    [TestClass]
    public class AccountCreationTests
    {
        private Mock<IAccountRepository>? _repo;
        private IValidationService? _validator;
        public TestContext? TestContext { get; set; }

        [TestInitialize]
        public void Init()
        {
            _repo = new Mock<IAccountRepository>();
            _validator = new BankCore.Core.Services.ValidationService();
        }

        [TestCleanup]
        public void Cleanup() => _repo = null;

        [DataTestMethod]
        [DataRow("Alice", "1234567890123", 150.00)]
        [DataRow("Bob", "2234567890123", 200.00)]
        [TestCategory("Functional")]
        public void CreateAccount_ValidData_Succeeds_DataRows(string owner, string idNumber, double deposit)
        {
            var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
            var res = svc.CreateAccount(owner, idNumber, AccountType.Savings, (decimal)deposit, "BR001");
            Assert.IsTrue(res.IsSuccess);
            _repo.Verify(r => r.Add(It.IsAny<Account>()), Times.Once);
        }

        [DataTestMethod]
        [DataRow(99.99, true)]
        [DataRow(100.00, false)]
        public void CreateAccount_MinDepositBoundary(double deposit, bool expectFailure)
        {
            var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
            var r = svc.CreateAccount("X", "1234567890123", AccountType.Savings, (decimal)deposit, "BR001");
            if (expectFailure)
                Assert.IsFalse(r.IsSuccess);
            else
                Assert.IsTrue(r.IsSuccess);
        }

        [DataTestMethod]
        [DataRow("", "1234567890123")]
        [DataRow("  ", "1234567890123")]
        public void CreateAccount_InvalidName_ValidationFails(string owner, string idNumber)
        {
            var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
            var res = svc.CreateAccount(owner, idNumber, AccountType.Savings, 150m, "BR001");
            Assert.IsFalse(res.IsSuccess);
            StringAssert.Contains(res.Message, "Invalid owner name");
        }

        [DataTestMethod]
        [DataRow("X", "BADBR")]
        [DataRow("Y", "BR!@#")]
        [TestCategory("Regression")]
        public void CreateAccount_InvalidBranch_Throws(string owner, string branch)
        {
            // Make validator return invalid branch
            var badValidator = new Mock<IValidationService>();
            badValidator.Setup(v => v.IsValidBranchCode(It.IsAny<string>())).Returns(false);
            var svc = new BankCore.Core.Services.AccountService(_repo!.Object, badValidator.Object, Mock.Of<IAuditService>());
            var res = svc.CreateAccount(owner, "ID12345678901", AccountType.Savings, 200m, branch);
            Assert.IsFalse(res.IsSuccess);
        }

        [TestMethod]
        [Ignore("Demonstration: unstable integration test - ignored until infra is available")]
        public void CreateAccount_Integration_Ignored()
        {
            // Placeholder for an integration test that should be ignored in CI
        }

        [TestMethod]
        public void AccountNumber_Format_IsCorrect()
        {
            _repo!.Setup(r => r.Add(It.IsAny<Account>())).Callback<Account>(a => { a.AccountNumber = "BC1000000001"; });
            var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
            var res = svc.CreateAccount("John", "1234567890123", AccountType.Savings, 150m, "BR001");
            Assert.IsTrue(res.IsSuccess);
            StringAssert.StartsWith(res.Data.AccountNumber, "BC");
            StringAssert.Matches(res.Data.AccountNumber, new System.Text.RegularExpressions.Regex("^BC\\d{10}$"));
        }

        [TestMethod]
        public void GetAccountsByOwner_CollectionAssertExample()
        {
            var list = new List<Account> { new Account { Id = 1 }, new Account { Id = 2 } };
            _repo!.Setup(r => r.GetByOwnerIdNumber("ID1")).Returns(list);
            var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
            var res = svc.GetAccountsByOwner("ID1");
            Assert.IsTrue(res.IsSuccess);
            CollectionAssert.AreEqual(list, res.Data);
        }
    }
}

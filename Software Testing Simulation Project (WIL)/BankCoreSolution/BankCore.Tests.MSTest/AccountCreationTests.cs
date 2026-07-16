using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AccountCreationTests
{
    private Mock<IAccountRepository>? _repoMock;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Init()
    {
        _repoMock = new Mock<IAccountRepository>();
        // default behaviour: Add stores account (no-op for mock)
    }

    [TestCleanup]
    public void Cleanup()
    {
        _repoMock = null;
    }

    [DataTestMethod]
    [DataRow("Alice", "SAV", 100.0)]
    [DataRow("Bob", "CHK", 0.0)]
    [TestCategory("Functional")]
    public void CreateAccount_WithValidData_Succeeds(string owner, string type, double initialDeposit)
    {
        var repo = _repoMock!.Object;
        var svc = new BankCore.Core.Services.AccountService(repo);

        var result = svc.CreateAccount(owner, "ID123", BankCore.Core.Models.AccountType.Savings, (decimal)initialDeposit, "001");

        Assert.IsTrue(result.Success);
        _repoMock!.Verify(r => r.Add(It.IsAny<Account>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    [TestCategory("Regression")]
    public void CreateAccount_InvalidOwner_Throws()
    {
        var repo = _repoMock!.Object;
        var svc = new BankCore.Core.Services.AccountService(repo);

        // empty owner should throw ArgumentException per validation rules
        svc.CreateAccount("", "ID123", BankCore.Core.Models.AccountType.Current, 0m, "001");
    }

    [TestMethod]
    [Ignore("Demonstration of an ignored test — implement later when validation rules evolve")]
    public void IgnoredTest_Placeholder()
    {
    }

    [DataTestMethod]
    [DataRow("Alice", "Savings", 50.0)]
    [DataRow("Bob", "Current", 100.0)]
    [TestCategory("Regression")]
    public void CreateAccount_MinDeposit_Fails(string owner, string type, double initialDeposit)
    {
        var repo = _repoMock!.Object;
        var svc = new BankCore.Core.Services.AccountService(repo, Mock.Of<BankCore.Core.Interfaces.IValidationService>(), Mock.Of<BankCore.Core.Interfaces.IAuditService>());

        var ex = Assert.ThrowsException<InvalidOperationException>(() => svc.CreateAccount(owner, "IDX", BankCore.Core.Models.AccountType.Savings, (decimal)initialDeposit, "001"));
    }

    [DataTestMethod]
    [DataRow("", "Savings")]
    [DataRow(null, "Current")]
    [TestCategory("Functional")]
    public void CreateAccount_InvalidOwnerName_Throws_Data(string owner, string type)
    {
        var repo = _repoMock!.Object;
        var svc = new BankCore.Core.Services.AccountService(repo, Mock.Of<BankCore.Core.Interfaces.IValidationService>(), Mock.Of<BankCore.Core.Interfaces.IAuditService>());
        Assert.ThrowsException<ArgumentException>(() => svc.CreateAccount(owner ?? string.Empty, "IDX", BankCore.Core.Models.AccountType.Savings, 100m, "001"));
    }
}

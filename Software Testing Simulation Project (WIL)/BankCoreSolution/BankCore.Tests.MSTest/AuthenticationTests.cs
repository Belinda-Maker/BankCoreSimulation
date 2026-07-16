using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AuthenticationTests
{
    private Mock<IUserRepository>? _userRepoMock;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Setup()
    {
        _userRepoMock = new Mock<IUserRepository>();
        // Use TestContext properties to avoid hardcoding secrets in tests
        if (TestContext != null && TestContext.Properties.Contains("TestUserPassword"))
        {
            // trivial example — production tests should use a secure store
        }
    }

    [TestCleanup]
    public void Teardown()
    {
        _userRepoMock = null;
    }

    [TestMethod]
    [TestCategory("Smoke")]
    public void Login_ValidCredentials_ReturnsSession()
    {
        var user = new User { Id = 1, Username = "tester", PasswordHash = "hash", IsActive = true };
        _userRepoMock!.Setup(r => r.FindByUsername("tester")).Returns(user);

        var auth = new BankCore.Core.Services.AuthService(_userRepoMock.Object, null!, null!, null!);

        var res = auth.Login("tester", "pass");

        Assert.IsTrue(res.Success);
    }

    [TestMethod]
    public void ChangePassword_RespectsPolicy()
    {
        var auth = new BankCore.Core.Services.AuthService(_userRepoMock!.Object, null!, null!, null!);

        var result = auth.ChangePassword(1, "Old1!", "NewStrongPass1!");

        Assert.IsTrue(result.Success);
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AuthenticationFullTests
{
    private Mock<IUserRepository>? _userRepo;
    private Mock<ISessionRepository>? _sessionRepo;
    private Mock<IPasswordHasher>? _hasher;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Init()
    {
        _userRepo = new Mock<IUserRepository>();
        _sessionRepo = new Mock<ISessionRepository>();
        _hasher = new Mock<IPasswordHasher>();
    }

    [TestMethod]
    public void Login_UsingTestContextProperties()
    {
        // Demonstrates using TestContext properties; will be inconclusive if not provided
        var userName = TestDataHelper.Get(TestContext, "TestUserName", string.Empty);
        var pwd = TestDataHelper.Get(TestContext, "TestUserPassword", string.Empty);
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(pwd))
        {
            Assert.Inconclusive("TestContext properties TestUserName/TestUserPassword not set.");
            return;
        }

        var user = new User { Id = 99, Username = userName, PasswordHash = "h", Salt = "s" };
        _userRepo!.Setup(r => r.GetByUsername(userName)).Returns(user);
        _hasher!.Setup(h => h.VerifyPassword(pwd, "h", "s")).Returns(true);

        var svc = new BankCore.Core.Services.AuthService(_userRepo.Object, _sessionRepo!.Object, _hasher.Object, Mock.Of<IAuditService>());
        var res = svc.Login(userName, pwd);
        Assert.IsTrue(res.IsSuccess);
    }

    [TestMethod]
    public void Session_TokenExpiry_BlocksAccess()
    {
        var s = new Session { Token = "expired", UserId = 5, IsActive = true, ExpiresAt = DateTime.UtcNow.AddHours(-1), Role = UserRole.Teller };
        _sessionRepo!.Setup(r => r.GetByToken("expired")).Returns(s);
        var svc = new BankCore.Core.Services.AuthService(_userRepo!.Object, _sessionRepo.Object, _hasher!.Object, Mock.Of<IAuditService>());
        var ok = svc.HasPermission("expired", "DEPOSIT");
        Assert.IsFalse(ok);
    }

    [TestMethod]
    public void RoleAccess_TellerCannotApproveLoan()
    {
        var s = new Session { Token = "tkn2", UserId = 6, IsActive = true, ExpiresAt = DateTime.UtcNow.AddHours(1), Role = UserRole.Teller };
        _sessionRepo!.Setup(r => r.GetByToken("tkn2")).Returns(s);
        var svc = new BankCore.Core.Services.AuthService(_userRepo!.Object, _sessionRepo.Object, _hasher!.Object, Mock.Of<IAuditService>());
        var ok = svc.HasPermission("tkn2", "APPROVE_LOAN");
        Assert.IsFalse(ok);
    }

    [TestCleanup]
    public void Cleanup() { _userRepo = null; _sessionRepo = null; _hasher = null; }

    [TestMethod]
    public void Login_ValidCredentials_ReturnsSession()
    {
        var user = new User { Id = 1, Username = "tester", PasswordHash = "h", Salt = "s", Role = UserRole.Teller };
        _userRepo!.Setup(r => r.GetByUsername("tester")).Returns(user);
        _hasher!.Setup(h => h.VerifyPassword("pass", "h", "s")).Returns(true);
        _sessionRepo!.Setup(s => s.Add(It.IsAny<Session>()));

        var svc = new BankCore.Core.Services.AuthService(_userRepo.Object, _sessionRepo.Object, _hasher.Object, Mock.Of<IAuditService>());
        var res = svc.Login("tester", "pass");
        Assert.IsTrue(res.IsSuccess);
        Assert.IsNotNull(res.Data);
    }

    [TestMethod]
    public void Login_InvalidPassword_Fails()
    {
        var user = new User { Id = 2, Username = "j", PasswordHash = "h", Salt = "s" };
        _userRepo!.Setup(r => r.GetByUsername("j")).Returns(user);
        _hasher!.Setup(h => h.VerifyPassword(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);
        var svc = new BankCore.Core.Services.AuthService(_userRepo.Object, _sessionRepo!.Object, _hasher.Object, Mock.Of<IAuditService>());
        var res = svc.Login("j", "wrong");
        Assert.IsFalse(res.IsSuccess);
    }

    [TestMethod]
    public void Logout_EndsSession()
    {
        var s = new Session { Token = "t", UserId = 1, IsActive = true, ExpiresAt = DateTime.UtcNow.AddHours(1) };
        _sessionRepo!.Setup(r => r.GetByToken("t")).Returns(s);
        _sessionRepo.Setup(r => r.Update(It.IsAny<Session>()));
        var svc = new BankCore.Core.Services.AuthService(_userRepo!.Object, _sessionRepo.Object, _hasher!.Object, Mock.Of<IAuditService>());
        svc.Logout("t");
        _sessionRepo.Verify(r => r.Update(It.Is<Session>(ss => ss.IsActive == false)), Times.Once);
    }

    [TestMethod]
    public void ChangePassword_Succeeds_WithValidCurrent()
    {
        var s = new Session { Token = "tk", UserId = 3, IsActive = true, ExpiresAt = DateTime.UtcNow.AddHours(1) };
        var user = new User { Id = 3, PasswordHash = "h", Salt = "s" };
        _sessionRepo!.Setup(r => r.GetByToken("tk")).Returns(s);
        _userRepo!.Setup(r => r.GetById(3)).Returns(user);
        _hasher!.Setup(h => h.VerifyPassword("old", "h", "s")).Returns(true);
        _hasher.Setup(h => h.HashPassword("new")).Returns(("nh","ns"));
        var svc = new BankCore.Core.Services.AuthService(_userRepo.Object, _sessionRepo.Object, _hasher.Object, Mock.Of<IAuditService>());
        var res = svc.ChangePassword("tk", "old", "new");
        Assert.IsTrue(res.IsSuccess);
    }
}

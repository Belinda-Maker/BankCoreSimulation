using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IPasswordHasher _hasher;
    private readonly IAuditService _audit;

    // Simple role -> permissions map for demo purposes
    private static readonly Dictionary<UserRole, string[]> RolePermissions = new()
    {
        { UserRole.Admin,   new[] { "*" } },
        { UserRole.Manager, new[] { "CREATE_ACCOUNT","APPROVE_LOAN","REJECT_LOAN","GENERATE_REPORT" } },
        { UserRole.Teller,  new[] { "DEPOSIT","WITHDRAW","TRANSFER","REVERSE_TRANSACTION" } },
        { UserRole.Auditor, new[] { "GENERATE_REPORT" } }
    };

    public AuthService(IUserRepository userRepo, ISessionRepository sessionRepo, IPasswordHasher hasher, IAuditService audit, IValidationService? validator = null)
    {
        _userRepo = userRepo;
        _sessionRepo = sessionRepo;
        _hasher = hasher;
        _audit = audit;
    }

    public OperationResult<Session> Login(string username, string password)
    {
        var user = _userRepo.GetByUsername(username);
        if (user == null) return OperationResult<Session>.Failure("Invalid credentials");
        if (user.IsLocked) return OperationResult<Session>.Failure("Account locked");

        if (!_hasher.VerifyPassword(password, user.PasswordHash, user.Salt))
            return OperationResult<Session>.Failure("Invalid credentials");

        // create session
        var token = Guid.NewGuid().ToString();
        var session = new Session { Token = token, UserId = user.Id, Username = user.Username, Role = user.Role, ExpiresAt = DateTime.UtcNow.AddHours(2) };
        _sessionRepo.Add(session);

        _audit.Log("LOGIN", user.Username, "User logged in", token, true, string.Empty);
        return OperationResult<Session>.Success(session);
    }

    public bool HasPermission(string token, string permission)
    {
        var s = _sessionRepo.GetByToken(token);
        if (s == null || !s.IsValid) return false;
        var perms = RolePermissions.GetValueOrDefault(s.Role, Array.Empty<string>());
        if (perms == null) return false;
        if (Array.Exists(perms, p => p == "*")) return true;
        return Array.Exists(perms, p => p == permission);
    }

    public OperationResult<bool> ChangePassword(string token, string currentPassword, string newPassword)
    {
        var s = _sessionRepo.GetByToken(token);
        if (s == null || !s.IsValid) return OperationResult<bool>.Failure("Invalid session");
        var user = _userRepo.GetById(s.UserId);
        if (user == null) return OperationResult<bool>.Failure("User not found");
        if (!_hasher.VerifyPassword(currentPassword, user.PasswordHash, user.Salt)) return OperationResult<bool>.Failure("Current password incorrect");

        var (hash, salt) = _hasher.HashPassword(newPassword);
        user.PasswordHash = hash;
        user.Salt = salt;
        _userRepo.Update(user);
        _audit.Log("CHANGE_PASSWORD", user.Username, "Password changed", user.Id.ToString(), true, string.Empty);
        return OperationResult<bool>.Success(true, "Password changed");
    }

    public void Logout(string token)
    {
        var s = _sessionRepo.GetByToken(token);
        if (s == null) return;
        s.IsActive = false;
        _sessionRepo.Update(s);
        _audit.Log("LOGOUT", s.Username, "User logged out", token, true, string.Empty);
    }
}

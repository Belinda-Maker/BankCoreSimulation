using BankCore.Core;
using BankCore.Core.Models;

namespace BankCore.Core.Interfaces;

public interface IAuthService
{
    OperationResult<Session> Login(string username, string password);
    bool HasPermission(string token, string permission);
    OperationResult<bool> ChangePassword(string token, string currentPassword, string newPassword);
    void Logout(string token);
}

using System;
using System.Security.Cryptography;
using System.Text;
using BankCore.Core.Interfaces;

namespace BankCore.Core.Services;

public class PasswordHasher : IPasswordHasher
{
    public (string hash, string salt) HashPassword(string password) // <-- NOTE THE TUPLE RETURN
    {
        string salt = Guid.NewGuid().ToString();
        string hash = ComputeHash(password, salt);
        return (hash, salt); // <-- returns both
    }

    public bool VerifyPassword(string password, string hash, string salt)
    {
        string computed = ComputeHash(password, salt);
        return computed == hash;
    }

    private static string ComputeHash(string password, string salt)
    {
        using var sha = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
        byte[] hashBytes = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}

namespace BankCore.Core.Models;

using System;

public class Session
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(1);
    public bool IsValid => DateTime.UtcNow < ExpiresAt && IsActive;
    public bool IsActive { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Teller;
}

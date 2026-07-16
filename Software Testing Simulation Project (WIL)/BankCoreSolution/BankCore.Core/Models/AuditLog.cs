namespace BankCore.Core.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty; 
    public string RelatedReference { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; } 
    public string Action { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Details { get; set; } = string.Empty;
}
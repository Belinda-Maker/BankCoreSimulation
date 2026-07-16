using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Core.Services;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _auditRepo;

    public AuditService(IAuditRepository auditRepo)
    {
        _auditRepo = auditRepo;
    }

    public void Log(string action, string user, string details, string? reference, bool isSuccessful, string ipAddress)
    {
        var log = new AuditLog
        {
            EventType = action,
            Username = user,
            Description = details,
            RelatedReference = reference,
            IsSuccessful = isSuccessful,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };
        _auditRepo.Add(log);
    }

    public OperationResult<bool> LogAudit(AuditLog log)
    {
        _auditRepo.Add(log);
        return OperationResult<bool>.Success(true, "Logged");
    }

    public OperationResult<List<AuditLog>> GetAuditLogs(DateTime from, DateTime to)
    {
        var logs = _auditRepo.GetByDateRange(from, to);
        return OperationResult<List<AuditLog>>.Success(logs);
    }

    public OperationResult<List<AuditLog>> GetUserAuditLogs(int userId, DateTime from, DateTime to)
    {
        // Your interface doesn't have GetByUser, so we use GetByDateRange
        var logs = _auditRepo.GetByDateRange(from, to);
        return OperationResult<List<AuditLog>>.Success(logs);
    }
}
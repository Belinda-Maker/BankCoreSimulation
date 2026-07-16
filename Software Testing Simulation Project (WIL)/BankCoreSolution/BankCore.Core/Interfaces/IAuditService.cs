using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Core.Interfaces;

public interface IAuditService
{
    void Log(string action, string user, string details, string? reference, bool isSuccessful, string ipAddress);
    OperationResult<bool> LogAudit(AuditLog log);
    OperationResult<List<AuditLog>> GetAuditLogs(DateTime from, DateTime to);
    OperationResult<List<AuditLog>> GetUserAuditLogs(int userId, DateTime from, DateTime to);
}

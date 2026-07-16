using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Core.Interfaces;

public interface IAuditRepository
{
    void Add(AuditLog log);
    List<AuditLog> GetByDateRange(DateTime from, DateTime to);
}
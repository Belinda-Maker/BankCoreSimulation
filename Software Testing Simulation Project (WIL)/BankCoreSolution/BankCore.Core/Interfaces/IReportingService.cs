namespace BankCore.Core.Interfaces;

public interface IReportingService
{
    void GenerateMonthlyReport(int month, int year);
    BankCore.Core.OperationResult<BankCore.Core.Models.AccountStatement> GenerateStatement(int accountId, System.DateTime from, System.DateTime to);
    BankCore.Core.OperationResult<System.Collections.Generic.List<BankCore.Core.Models.AuditLog>> GetAuditLog(System.DateTime from, System.DateTime to);
    BankCore.Core.OperationResult<string> GenerateSummaryReport(System.DateTime reportDate);
}

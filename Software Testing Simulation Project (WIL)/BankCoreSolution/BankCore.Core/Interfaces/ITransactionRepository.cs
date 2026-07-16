using BankCore.Core.Models;

namespace BankCore.Core.Interfaces;

public interface ITransactionRepository
{
    Transaction? GetById(int id);
    Transaction? GetByReference(string reference);
    List<Transaction> GetByAccountId(int accountId);
    List<Transaction> GetByDateRange(int accountId, DateTime startDate, DateTime endDate);
    void Add(Transaction transaction);
    void Update(Transaction transaction);
    bool ReferenceExists(string reference);
}

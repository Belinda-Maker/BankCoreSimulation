using BankCore.Core.Models;

namespace BankCore.Core.Interfaces;

public interface IAccountRepository
{
    Account? GetById(int id);
    Account? GetByAccountNumber(string accountNumber);
    List<Account> GetByOwnerIdNumber(string idNumber);
    List<Account> GetAll();
    void Add(Account account);
    void Delete(int id);
    bool AccountNumberExists(string n);
    void Update(Account account);
}
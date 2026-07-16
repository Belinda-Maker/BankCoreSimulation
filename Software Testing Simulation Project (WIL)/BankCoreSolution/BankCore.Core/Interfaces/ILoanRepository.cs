using BankCore.Core.Models;
using System.Collections.Generic;

namespace BankCore.Core.Interfaces;

public interface ILoanRepository
{
    void Add(Loan loan);
    void Update(Loan loan);
    Loan? GetById(int id);
    List<Loan> GetByAccountId(int accountId);
    Loan? GetByReference(string reference);
    List<Loan> GetByStatus(LoanStatus status);
}

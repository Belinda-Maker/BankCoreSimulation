using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BankCore.Core.Services;

public class ValidationService : IValidationService
{
    public ValidationService() { }
    // Backwards-compatible wrapper used by some test projects
    public bool ValidateAmount(decimal amount) => IsValidAmount(amount);
    public bool IsValidAmount(decimal amount)
    {
        // enforce a sensible minimum and a high maximum for amounts
        return amount >= 0.01m && amount <= 999999.99m;
    }

    public bool IsValidAccount(int accountId)
    {
        return accountId > 0;
    }

    public bool IsValidSouthAfricanIdNumber(string idNumber)
    {
        if (string.IsNullOrWhiteSpace(idNumber) || idNumber.Length != 13)
            return false;

        // Basic check - all digits
        return idNumber.All(char.IsDigit);
    }

    public bool IsValidAccountNumber(string accountNumber)
    {
        return !string.IsNullOrWhiteSpace(accountNumber) && accountNumber.Length >= 8;
    }

    // Keep single IsValidAmount implementation required by the interface.

    public bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length >= 2;
    }

    public bool IsValidUsername(string username)
    {
        return !string.IsNullOrWhiteSpace(username) && username.Length >= 3;
    }

    public bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
    }
    
    public bool IsValidBranchCode(string branchCode)
    {
       return !string.IsNullOrWhiteSpace(branchCode) && branchCode.Length == 6;
    }

}



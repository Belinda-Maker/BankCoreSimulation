using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;

using BankCore.Core;

namespace BankCore.Tests.NSTest.Helpers;

public class ValidationService
{
    public ValidationService() { }

    public OperationResult<bool> ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            return OperationResult<bool>.Failure("Amount must be greater than 0");

        if (amount > 1000000)
            return OperationResult<bool>.Failure("Amount exceeds maximum limit");

        return OperationResult<bool>.Success(true);
    }

    public OperationResult<bool> ValidateAccountNumber(string accountNumber) => null!;
    public OperationResult<bool> ValidatePassword(string password) => null!;
    public OperationResult<bool> ValidateUsername(string username) => null!;
}

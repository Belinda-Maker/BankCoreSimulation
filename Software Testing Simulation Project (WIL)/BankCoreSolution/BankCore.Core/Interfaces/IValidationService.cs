namespace BankCore.Core.Interfaces;

public interface IValidationService
{
    bool IsValidAmount(decimal amount);
    bool IsValidAccount(int accountId);
    bool IsValidName(String name);
    bool IsValidSouthAfricanIdNumber(String idNumber);
    bool IsValidAccountNumber(String accountNumber);
    bool IsValidUsername(String username);
    bool IsValidPassword(String password);
    bool IsValidBranchCode(String branchCode);

}
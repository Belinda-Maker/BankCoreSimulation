using NUnit.Framework;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System.Collections;

namespace BankCore.Tests.NUnit
{
    [TestFixture]
    public class TransactionDecisionTableTests
    {
        // Build TestCaseSource with all 8 combinations of three boolean rules
        // Parameters: accountActive, amountValid (sufficient balance), dailyLimitOk, expectedSuccess
        public static IEnumerable DecisionTableSource()
        {
            yield return new TestCaseData(true, true, true, true).SetName("C1_AllTrue_Approve");
            yield return new TestCaseData(true, true, false, false).SetName("C2_LimitExceeded_Reject");
            yield return new TestCaseData(true, false, true, false).SetName("C3_InsufficientFunds_Reject");
            yield return new TestCaseData(true, false, false, false).SetName("C4_FundsAndLimit_Reject");
            yield return new TestCaseData(false, true, true, false).SetName("C5_AccountNotActive_Reject");
            yield return new TestCaseData(false, true, false, false).SetName("C6_AccountNotActiveLimit_Reject");
            yield return new TestCaseData(false, false, true, false).SetName("C7_AccountNotActiveInsuffFunds_Reject");
            yield return new TestCaseData(false, false, false, false).SetName("C8_AllFalse_Reject");
        }

        [Test, TestCaseSource(nameof(DecisionTableSource))]
        public void ProcessTransaction_DecisionTable_NUnit(bool accountActive, bool amountValid, bool dailyLimitOk, bool expected)
        {
            var acctRepo = new Mock<IAccountRepository>();
            var txnRepo = new Mock<ITransactionRepository>();
            var validator = new Mock<IValidationService>();
            var audit = new Mock<IAuditService>();

            var account = new Account
            {
                Id = 1,
                Status = accountActive ? AccountStatus.Active : AccountStatus.Closed,
                Balance = amountValid ? 100m : 0m,
                DailyWithdrawnToday = dailyLimitOk ? 0m : 10000m,
                DailyWithdrawalLimit = 500m
            };

            acctRepo.Setup(r => r.GetById(1)).Returns(account);

            var svc = new TransactionService(acctRepo.Object, txnRepo.Object, validator.Object, audit.Object);

            var result = svc.Withdraw(1, 10m, "DT", "tester");

            Assert.Multiple(() =>
            {
                Assert.That(result.IsSuccess, Is.EqualTo(expected));
            });
        }
    }
}

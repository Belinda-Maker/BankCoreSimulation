using BankCore.Core.Services;
using BankCore.Data.Repositories;
using BankCore.Data.Seed;
using BankCore.App.Menus;

// ── Compose the application ──────────────────────────────────────────────────
var accountRepo  = new InMemoryAccountRepository();
var txnRepo      = new InMemoryTransactionRepository();
var loanRepo     = new InMemoryLoanRepository();
var userRepo     = new InMemoryUserRepository();
var auditRepo    = new InMemoryAuditRepository();
var sessionRepo  = new InMemorySessionRepository();

var hasher      = new PasswordHasher();
var validator = new BankCore.Core.Services.ValidationService();
var auditSvc = new BankCore.Core.Services.AuditService(auditRepo);
var accountSvc = new BankCore.Core.Services.AccountService(accountRepo, validator, auditSvc);
var txnSvc = new BankCore.Core.Services.TransactionService(accountRepo, txnRepo, validator, auditSvc);
var authSvc = new BankCore.Core.Services.AuthService(userRepo, sessionRepo, hasher, auditSvc, validator);

// ── Seed demo data ────────────────────────────────────────────────────────────
DataSeeder.Seed(accountRepo, userRepo, hasher);

// ── Launch ────────────────────────────────────────────────────────────────────
Console.Title = "BankCore Enterprise Management System v1.0";
var loanSvc = new BankCore.Core.Services.LoanService(loanRepo, accountRepo, validator, auditSvc);
var interestCalc = new BankCore.Core.Services.InterestCalculator();
var reportSvc = new BankCore.Core.Services.ReportingService(accountRepo, txnRepo, auditRepo);
var shell = new BankCore.App.Menus.MainMenu(authSvc, accountSvc, txnSvc, loanSvc, interestCalc, reportSvc, validator);
shell.Run();

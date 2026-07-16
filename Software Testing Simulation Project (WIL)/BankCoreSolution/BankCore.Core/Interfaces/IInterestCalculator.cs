namespace BankCore.Core.Interfaces;

using System;
using System.Collections.Generic;

public interface IInterestCalculator
{
    decimal SimpleInterest(decimal principal, decimal annualRate, int months);
    decimal CompoundInterest(decimal principal, decimal annualRate, int months, int compoundingFrequency);
    decimal DailyInterest(decimal principal, decimal annualRate, int days);
    decimal FutureValue(decimal principal, decimal annualRate, int months, bool isCompound = true);
    decimal EffectiveAnnualRate(decimal nominalRate, int compoundingFrequency);
}

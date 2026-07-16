using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankCore.Core.Models;

public enum AccountStatus
{
    Active,
    Inactive,
    Closed,
    Frozen,
    Dormant,
}
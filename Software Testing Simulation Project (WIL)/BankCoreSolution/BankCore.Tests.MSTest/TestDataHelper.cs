using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System;

namespace BankCore.Tests.MSTest;

public static class TestDataHelper
{
    // Reads a property from TestContext properties with fallback
    public static string Get(TestContext? ctx, string key, string? fallback = null)
    {
        if (ctx == null) return fallback ?? string.Empty;
        if (ctx.Properties.Contains(key)) return ctx.Properties[key]?.ToString() ?? string.Empty;
        return fallback ?? string.Empty;
    }
}

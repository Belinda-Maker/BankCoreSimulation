using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankCore.Tests.NSTest
{
    // Minimal helper to provide test data to MSTest methods without hardcoding secrets.
    // It first checks TestContext.Properties, then environment variables as a fallback.
    public static class TestDataHelper
    {
        public static string Get(string key, TestContext? context)
        {
            if (context != null)
            {
                try
                {
                    // Use reflection to retrieve indexed property safely across MSTest versions
                    var props = context.Properties;
                    if (props != null)
                    {
                        var propsType = props.GetType();
                        var indexer = propsType.GetProperty("Item");
                        if (indexer != null)
                        {
                            var val = indexer.GetValue(props, new object[] { key });
                            if (val != null) return val.ToString();
                        }
                    }
                }
                catch
                {
                    // Best-effort - fall through to environment
                }
            }

            var env = Environment.GetEnvironmentVariable(key);
            return string.IsNullOrEmpty(env) ? string.Empty : env;
        }
    }
}

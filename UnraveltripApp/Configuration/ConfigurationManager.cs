using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace UnravelTripAutomationFramework.Configuration
{
    public static class ConfigurationManager
    {
        private static TestSettings? _settings;

        public static TestSettings GetSettings()
        {
            if (_settings != null) return _settings;

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _settings = config.GetSection("TestSettings").Get<TestSettings>()
                         ?? throw new InvalidOperationException(
                                "TestSettings section missing from appsettings.json");

            return _settings;
        }
    }
}

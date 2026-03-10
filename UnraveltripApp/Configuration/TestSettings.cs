using System;
using System.Collections.Generic;
using System.Text;

namespace UnravelTripAutomationFramework.Configuration
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string Browser { get; set; } = "chromium";
        public bool Headless { get; set; } = false;
        public int SlowMo { get; set; } = 0;
        public int DefaultTimeout { get; set; } = 30000;
        public bool TakeScreenshotOnFailure { get; set; } = true;
    }
}

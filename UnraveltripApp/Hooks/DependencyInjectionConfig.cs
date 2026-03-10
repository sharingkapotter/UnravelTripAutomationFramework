using Microsoft.Extensions.DependencyInjection;
using Reqnroll.Microsoft.Extensions.DependencyInjection;
using UnravelTripAutomationFramework.Drivers;

namespace UnravelTripAutomationFramework.Hooks
{
    public static class DependencyInjectionConfig
    {
        [ScenarioDependencies]
        public static IServiceCollection CreateServices()
        {
            var services = new ServiceCollection();

            // Register BrowserDriver — one instance per scenario
            services.AddScoped<BrowserDriver>();

            return services;
        }
    }
}
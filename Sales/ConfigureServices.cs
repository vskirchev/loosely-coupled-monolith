using Microsoft.Extensions.DependencyInjection;

namespace Sales;

public static class ConfigureServices
{
    public static void AddSalesServices(this IServiceCollection services)
    {
        services.AddTransient<SalesSubscriber>();
    }
}

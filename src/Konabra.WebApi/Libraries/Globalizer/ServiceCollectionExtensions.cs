using System.Globalization;

namespace Konabra.WebApi.Libraries.Globalizer
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGlobalizer(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services, nameof(services));

            services.AddHttpContextAccessor();
            services.AddScoped<HttpUserProvider>();
            services.AddScoped<IGlobalizer>(provider =>
            {
                return new DefaultGlobalizer(
                    timeProvider: TimeProvider.System,
                    deviceProvider: DeviceProvider.System,
                    userProvider: provider.GetRequiredService<HttpUserProvider>(),
                    culture: CultureInfo.CurrentCulture);
            });

            return services;
        }
    }
}
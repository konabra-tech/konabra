using Konabra.WebApi.Services.Accounts;
using Konabra.WebApi.Services.Accounts.Repositories;

namespace Konabra.WebApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Register your services here
            services.Configure<AccountServiceOptions>(options =>
            {
                options.Lockout.Enabled = true;
                options.Lockout.MaxFailedAttempts = 5;
                options.Lockout.Duration = TimeSpan.FromMinutes(15);
            });
            services.AddScoped<IAccountService, AccountService>();
            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Register your repositories here
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}

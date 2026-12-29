
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.EntityFrameworkCore;
using SharedPlatform.Identity.Infrastructure.Identity;
using SharedPlatform.Identity.Infrastructure.Persistence;

namespace SharedPlatform.Identity.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Identity")
            ?? throw new InvalidOperationException(
                "Connection string 'Identity' was not found.");

        services.AddDbContext<SharedPlatformIdentityDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.UseOpenIddict<Guid>();
        });

        services
            .AddIdentityCore<SharedPlatformIdentityUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<SharedPlatformIdentityDbContext>();

        services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseEntityFrameworkCore()
                    .UseDbContext<SharedPlatformIdentityDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            });

        return services;
    }
}

using LibraryMS.Source.Application.Contracts.Persistence;
using LibraryMS.Source.Application.Contracts.Repositories;
using LibraryMS.Source.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Source.Infraestructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString));
            options.UseLowerCaseNamingConvention();
        });

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork>(serviceProvider =>
            serviceProvider.GetRequiredService<AppDbContext>());

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        return services;
    }
}

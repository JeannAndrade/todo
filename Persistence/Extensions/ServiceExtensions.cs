using Application.Repositories;
using LumiaFoundation.Core.Utils;
using LumiaFoundation.EFRepository.Extensions;
using LumiaFoundation.EFRepository.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Configuration;
using Persistence.Context;
using Persistence.Management;

namespace Persistence.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigureDatabase(configuration);
        services.AddScoped<IRepositoryManager, RepositoryManager>();
        return services;
    }

    public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IConfiguration configuration) =>
    services.ConfigureMariaDbContext<TodoDbContext>(configuration);

    private static IServiceCollection ConfigureMariaDbContext<TContext>(
    this IServiceCollection services,
    IConfiguration configuration)
    where TContext : DbContext
    {
        var dbConnectionSettings = new DbConnectionSettings(
            Host: ConfigurationHelper.GetRequired(configuration, VariaveisDoBanco.Host),
            Port: ConfigurationHelper.GetRequired(configuration, VariaveisDoBanco.Porta),
            User: ConfigurationHelper.GetRequired(configuration, VariaveisDoBanco.Usuario),
            Password: ConfigurationHelper.GetRequired(configuration, VariaveisDoBanco.Senha),
            Database: ConfigurationHelper.GetRequired(configuration, VariaveisDoBanco.Banco),
            MajorVersion: ParseHelper.ToIntOrDefault(
                ConfigurationHelper.GetOptional(configuration, "DBMAJORVERSION"), 12),
            MinorVersion: ParseHelper.ToIntOrDefault(
                ConfigurationHelper.GetOptional(configuration, "DBMINORVERSION"), 3),
            BuildVersion: ParseHelper.ToIntOrDefault(
                ConfigurationHelper.GetOptional(configuration, "DBBUILDVERSION"), 3));

        var dbConnectionHelper = DbConnectionHelperFactory.BuildDbConnectionHelper(dbConnectionSettings);
        services.ConfigureMariaDbDatabase<TContext>(dbConnectionHelper, "Persistence");
        return services;
    }

}
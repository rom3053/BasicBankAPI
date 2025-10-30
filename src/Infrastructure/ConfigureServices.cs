using Application.Common.Interfaces;
using Infrastructure.Configurations;
using Infrastructure.Configurations.RabbitMq;
using Infrastructure.Persistence;
using Infrastructure.RabbitMq;
using Infrastructure.RabbitMq.Consumers;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureServices
{
    public static async Task<IServiceCollection> AddInfrastructureServicesAsync(this IServiceCollection services, IConfiguration configuration)
    {
        var config = GetBankApiConfig(configuration);
        var rabbitMqConfig = GetRabbitMqConfig(configuration);
        services.AddSingleton(typeof(BankApiConfig), config);
        services.AddSingleton(typeof(RabbitMqConfig), rabbitMqConfig);

        if (config.UseInMemoryDatabase)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("BankApiDb"));
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(config.ConnectionStrings.DefaultConnection,
                    builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
        }

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<AccountTransactionService>();
        services.AddSingleton<AccountTransactionsConsumer>();

        await ConfigRabbitMq(services, rabbitMqConfig);

        return services;
    }

    private static async Task ConfigRabbitMq(IServiceCollection services, RabbitMqConfig rabbitMqConfig)
    {
        var rabbitMqConfigurator = new RabbitMqConfigurator(rabbitMqConfig);
        await rabbitMqConfigurator.ConfigureQueuesAsync(channel =>
        {
            channel.DeclareQueue(RabbitMqQueueNames.AccountTransactionQueue);
        });
        services.AddSingleton<RabbitMqConnectionFactory>();
        services.AddScoped<IRabbitMqSenderService, RabbitMqSenderService>();
    }

    private static BankApiConfig GetBankApiConfig(IConfiguration configuration)
    {
        var config = new BankApiConfig();
        configuration.GetSection(BankApiConfig.ConfigName).Bind(config);
        return config;
    }

    private static RabbitMqConfig GetRabbitMqConfig(IConfiguration configuration)
    {
        var config = new RabbitMqConfig();
        configuration.GetSection(RabbitMqConfig.ConfigName).Bind(config);

        return config;
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VerstaDeliveryService.Application.Abstractions.Repositories;
using VerstaDeliveryService.Infrastructure.DataAccess.Converters;
using VerstaDeliveryService.Infrastructure.DataAccess.Handlers;
using VerstaDeliveryService.Infrastructure.DataAccess.Repositories;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Host=localhost;Database=orders;Username=postgres;Password=postgres";
        services.AddDbContext<OrderDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IOrderConverter, OrderConverter>();
        services.AddScoped<IOrderHandler, OrderHandler>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Converters;
using VerstaDeliveryService.Application.Services;

namespace VerstaDeliveryService.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderConverter, OrderConverter>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}

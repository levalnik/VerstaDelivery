using Microsoft.Extensions.DependencyInjection;
using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Services;
using VerstaOrderConverter.Converters;

namespace VerstaDeliveryService.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderConverter, OrderConverter>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}

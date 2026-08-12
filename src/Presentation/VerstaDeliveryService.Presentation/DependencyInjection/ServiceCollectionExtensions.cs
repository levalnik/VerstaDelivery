using Microsoft.Extensions.DependencyInjection;
using VerstaDeliveryService.Presentation.Handlers;
using VerstaDeliveryService.Presentation.Mappers;

namespace VerstaDeliveryService.Presentation.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection services)
    {
        services.AddSingleton<OrderMapper>();
        services.AddScoped<IOrdersHandler, OrdersHandler>();
        
        return services;
    }
}

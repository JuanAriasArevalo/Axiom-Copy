using Axiom.DataServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Axiom.DataServices;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAxiomDataServices(this IServiceCollection services)
    {
        var dataServiceType = typeof(IDataService<>);
        var registrations = typeof(ServiceCollectionExtensions).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .SelectMany(implementationType => implementationType.GetInterfaces()
                .Where(IsDataServiceInterface)
                .Select(serviceType => new { serviceType, implementationType }));

        foreach (var registration in registrations)
        {
            services.AddScoped(registration.serviceType, registration.implementationType);
        }

        return services;

        bool IsDataServiceInterface(Type interfaceType)
        {
            return interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == dataServiceType
                || interfaceType.GetInterfaces().Any(inheritedInterface =>
                    inheritedInterface.IsGenericType
                    && inheritedInterface.GetGenericTypeDefinition() == dataServiceType);
        }
    }
}

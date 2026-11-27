using System;
using Microsoft.Extensions.DependencyInjection;

namespace MSE.Services.Documents.Southend.IOC;

public sealed class ServiceProviderLocatorAdapter
{
    private readonly IServiceProvider _serviceProvider;

    public ServiceProviderLocatorAdapter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public T GetInstance<T>(string key) where T : notnull
    {
        return _serviceProvider.GetRequiredKeyedService<T>(key);
    }
}

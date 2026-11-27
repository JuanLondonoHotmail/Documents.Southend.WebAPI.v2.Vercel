using System;

namespace MSE.Services.Documents.Southend.IOC;

public sealed class ServiceProviderResolver : IOCResolver
{
    private readonly IServiceProvider _serviceProvider;

    public ServiceProviderResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IServiceProvider Resolve() => _serviceProvider;
}

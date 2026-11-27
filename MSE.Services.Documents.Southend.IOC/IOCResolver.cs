using System;

namespace MSE.Services.Documents.Southend.IOC;

public interface IOCResolver
{
    IServiceProvider Resolve();
}

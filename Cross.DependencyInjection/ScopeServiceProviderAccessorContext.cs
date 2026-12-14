﻿namespace Cross.DependencyInjection;

public class ScopeServiceProviderAccessorContext : IDisposable
{
    private readonly IScopeServiceProviderAccessor _scopeServiceProviderAccessor;
    private readonly IServiceProvider _previousServiceProvider;
    private bool _disposed;

    public ScopeServiceProviderAccessorContext(IServiceProvider serviceProvider)
    {
        _scopeServiceProviderAccessor = serviceProvider.GetService<IScopeServiceProviderAccessor>();

        if (_scopeServiceProviderAccessor != null)
        {
            // Remember outer ambient provider so nested contexts can restore it on dispose.
            _previousServiceProvider = _scopeServiceProviderAccessor.ServiceProvider;
            _scopeServiceProviderAccessor.ServiceProvider = serviceProvider;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_scopeServiceProviderAccessor != null)
        {
            _scopeServiceProviderAccessor.ServiceProvider = _previousServiceProvider;
        }
    }
}

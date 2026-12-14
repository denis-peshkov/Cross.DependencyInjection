namespace Cross.DependencyInjection.Tests;

[TestFixture]
public class ScopeServiceProviderAccessorContextTests
{
    [Test]
    public void GivenOuterContext_WhenInnerContextDisposed_ThenOuterProviderIsRestored()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IScopeServiceProviderAccessor, ScopeServiceProviderAccessor>();
        var root = services.BuildServiceProvider();

        var accessor = root.GetRequiredService<IScopeServiceProviderAccessor>();
        using var outerScope = root.CreateScope();
        using var innerScope = root.CreateScope();

        using (new ScopeServiceProviderAccessorContext(outerScope.ServiceProvider))
        {
            accessor.ServiceProvider.Should().BeSameAs(outerScope.ServiceProvider);

            using (new ScopeServiceProviderAccessorContext(innerScope.ServiceProvider))
            {
                accessor.ServiceProvider.Should().BeSameAs(innerScope.ServiceProvider);
            }

            accessor.ServiceProvider.Should().BeSameAs(outerScope.ServiceProvider);
        }

        accessor.ServiceProvider.Should().BeNull();
    }

    [Test]
    public void GivenNoPriorContext_WhenContextDisposed_ThenAmbientProviderIsCleared()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IScopeServiceProviderAccessor, ScopeServiceProviderAccessor>();
        var root = services.BuildServiceProvider();

        var accessor = root.GetRequiredService<IScopeServiceProviderAccessor>();
        using var scope = root.CreateScope();

        using (new ScopeServiceProviderAccessorContext(scope.ServiceProvider))
        {
            accessor.ServiceProvider.Should().BeSameAs(scope.ServiceProvider);
        }

        accessor.ServiceProvider.Should().BeNull();
    }
}

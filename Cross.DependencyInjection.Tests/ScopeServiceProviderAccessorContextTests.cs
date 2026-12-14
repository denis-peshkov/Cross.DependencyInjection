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

    [Test]
    public void GivenThreeNestedContexts_WhenDisposedInOrder_ThenProvidersRestoreCorrectly()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IScopeServiceProviderAccessor, ScopeServiceProviderAccessor>();
        var root = services.BuildServiceProvider();

        var accessor = root.GetRequiredService<IScopeServiceProviderAccessor>();
        using var scope1 = root.CreateScope();
        using var scope2 = root.CreateScope();
        using var scope3 = root.CreateScope();

        using (new ScopeServiceProviderAccessorContext(scope1.ServiceProvider))
        {
            using (new ScopeServiceProviderAccessorContext(scope2.ServiceProvider))
            {
                using (new ScopeServiceProviderAccessorContext(scope3.ServiceProvider))
                {
                    accessor.ServiceProvider.Should().BeSameAs(scope3.ServiceProvider);
                }

                accessor.ServiceProvider.Should().BeSameAs(scope2.ServiceProvider);
            }

            accessor.ServiceProvider.Should().BeSameAs(scope1.ServiceProvider);
        }

        accessor.ServiceProvider.Should().BeNull();
    }

    [Test]
    public void GivenAccessorNotRegistered_WhenContextUsed_ThenDoesNotThrow()
    {
        var root = new ServiceCollection().BuildServiceProvider();

        using var scope = root.CreateScope();
        using (new ScopeServiceProviderAccessorContext(scope.ServiceProvider))
        {
        }
    }

    [Test]
    public void GivenContext_WhenDisposedTwice_ThenSecondDisposeIsNoOp()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IScopeServiceProviderAccessor, ScopeServiceProviderAccessor>();
        var root = services.BuildServiceProvider();

        var accessor = root.GetRequiredService<IScopeServiceProviderAccessor>();
        using var scope = root.CreateScope();

        var context = new ScopeServiceProviderAccessorContext(scope.ServiceProvider);
        accessor.ServiceProvider.Should().BeSameAs(scope.ServiceProvider);

        context.Dispose();
        accessor.ServiceProvider.Should().BeNull();

        context.Dispose();
        accessor.ServiceProvider.Should().BeNull();
    }
}

namespace Cross.DependencyInjection.Tests;

[TestFixture]
public class ScopeServiceProviderAccessorTests
{
    [Test]
    public void GivenFreshAccessor_WhenServiceProviderNotSet_ThenReturnsNull()
    {
        var accessor = new ScopeServiceProviderAccessor();

        accessor.ServiceProvider.Should().BeNull();
    }

    [Test]
    public void GivenAccessor_WhenServiceProviderSet_ThenGetReturnsSameInstance()
    {
        var accessor = new ScopeServiceProviderAccessor();
        var services = new ServiceCollection();
        var provider = services.BuildServiceProvider();

        accessor.ServiceProvider = provider;

        accessor.ServiceProvider.Should().BeSameAs(provider);
    }

    [Test]
    public void GivenAccessorWithProvider_WhenReplaced_ThenGetReturnsNewProvider()
    {
        var accessor = new ScopeServiceProviderAccessor();
        var first = new ServiceCollection().BuildServiceProvider();
        var second = new ServiceCollection().BuildServiceProvider();

        accessor.ServiceProvider = first;
        accessor.ServiceProvider = second;

        accessor.ServiceProvider.Should().BeSameAs(second);
    }

    [Test]
    public void GivenAccessorWithProvider_WhenSetToNull_ThenGetReturnsNull()
    {
        var accessor = new ScopeServiceProviderAccessor();
        var provider = new ServiceCollection().BuildServiceProvider();

        accessor.ServiceProvider = provider;
        accessor.ServiceProvider = null;

        accessor.ServiceProvider.Should().BeNull();
    }
}

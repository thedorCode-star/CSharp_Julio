namespace GameStore.API.Tests;

/// <summary>
/// Custom WebApplicationFactory with test-specific configuration
/// </summary>
public class GameStoreWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Add any test-specific service configuration here
        });

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Environment", "Test" }
            });
        });

        base.ConfigureWebHost(builder);
    }
}


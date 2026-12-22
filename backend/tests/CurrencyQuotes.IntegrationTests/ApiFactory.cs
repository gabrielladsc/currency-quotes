using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CurrencyQuotes.IntegrationTests;

internal sealed class ApiFactory(string postgres, string mongo, string redis) : WebApplicationFactory<Program>
{
    /// <summary>Points to closed ports, for behavior that must not depend on any database.</summary>
    public static ApiFactory WithoutDatabases() => new(
        "Host=127.0.0.1;Port=1;Username=unused;Password=unused;Timeout=1",
        "mongodb://127.0.0.1:1/?serverSelectionTimeoutMS=1000",
        "127.0.0.1:1,connectTimeout=500");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Postgres", postgres);
        builder.UseSetting("ConnectionStrings:Mongo", mongo);
        builder.UseSetting("ConnectionStrings:Redis", redis);
    }
}

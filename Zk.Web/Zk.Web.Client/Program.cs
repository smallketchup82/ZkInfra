using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Zk.Web.Client;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        await builder.Build().RunAsync();
    }
}
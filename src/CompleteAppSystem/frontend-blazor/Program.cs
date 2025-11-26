using frontend_blazor;
using frontend_blazor.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
});

// Configure GraphQL service
// For Blazor WASM, these run in the browser so we use the Caddy proxy URLs
// In production, these could be configured via appsettings.json at publish time
var graphQLEndpoint =
    builder.Configuration.GetValue<string>("GraphQLEndpoint") ?? "http://localhost/graphql";

// If the endpoint is a relative path, convert it to an absolute URL
if (graphQLEndpoint.StartsWith("/"))
{
    var baseUri = new Uri(builder.HostEnvironment.BaseAddress);
    graphQLEndpoint = $"{baseUri.Scheme}://{baseUri.Authority}{graphQLEndpoint}";
}

builder.Services.AddSingleton(new GraphQLService(graphQLEndpoint));

// Configure Socket.IO service using JavaScript interop
// For Blazor WASM, we use the browser's native Socket.IO via JS interop
builder.Services.AddScoped<SocketIOServiceJS>(sp =>
{
    var jsRuntime = sp.GetRequiredService<IJSRuntime>();
    // Use "/" as the URL (same origin) and specify the custom path
    return new SocketIOServiceJS(jsRuntime, "/", "/social-comments/socket.io");
});

await builder.Build().RunAsync();

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Taskify.Web.Services;

namespace Taskify.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        // Configure HttpClient for API communication
        var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7013/";
        
        // Register custom authentication provider
        builder.Services.AddScoped<CustomAuthenticationStateProvider>();
        builder.Services.AddScoped<AuthenticationStateProvider>(provider => 
            provider.GetRequiredService<CustomAuthenticationStateProvider>());

        // Register HTTP client with authorization handler
        builder.Services.AddScoped<AuthorizationMessageHandler>();
        
        builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        }).AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddHttpClient<IProjectsApiService, ProjectsApiService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        }).AddHttpMessageHandler<AuthorizationMessageHandler>();

        // Register additional HttpClient for non-auth requests
        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

        // Add authorization services
        builder.Services.AddAuthorizationCore();

        await builder.Build().RunAsync();
    }
}

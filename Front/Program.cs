using Blazored.LocalStorage;
using Front.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Front
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Local storage
            builder.Services.AddBlazoredLocalStorage();

            // Auth HTTP handler
            builder.Services.AddScoped<AuthHttpMessageHandler>();

            // HTTP client pointing to your API
            builder.Services.AddHttpClient("API", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5281");
            })
            .AddHttpMessageHandler<AuthHttpMessageHandler>();

            builder.Services.AddScoped(sp =>
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

            // Auth
            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
                sp.GetRequiredService<CustomAuthenticationStateProvider>());
            builder.Services.AddAuthorizationCore();

            // Services
            builder.Services.AddScoped<ArticleService>();
            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<CartService>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<AccountService>();
            builder.Services.AddScoped<PaymentService>();

            await builder.Build().RunAsync();
        }
    }
}

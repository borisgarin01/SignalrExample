using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SignalrExample.Hubs;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);
        webApplicationBuilder.Services.AddSignalR();
        webApplicationBuilder.Services.AddRazorPages();
        WebApplication webApplication = webApplicationBuilder.Build();
        webApplication.MapRazorPages();
        webApplication.UseStaticFiles();
        webApplication.MapHub<ChatHub>("/chat");
        webApplication.Run();
    }
}
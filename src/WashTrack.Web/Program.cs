using Microsoft.AspNetCore.Components.Authorization;
using Supabase;
using WashTrack.Application;
using WashTrack.Infrastructure.Services;
using WashTrack.Web.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// One Supabase client per signed-in user session, so each person keeps their own login.
builder.Services.AddScoped(_ =>
{
    var client = new Supabase.Client(builder.Configuration["Supabase:Url"]!, builder.Configuration["Supabase:Key"]!,
        new SupabaseOptions { AutoRefreshToken = true, AutoConnectRealtime = false });
    client.InitializeAsync().GetAwaiter().GetResult();
    return client;
});

builder.Services.AddScoped<SupabaseAuthService>();
builder.Services.AddScoped<IAuthService>(sp => sp.GetRequiredService<SupabaseAuthService>());
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SupabaseAuthService>());
builder.Services.AddScoped<SupabaseOrderAndTrackingService>();
builder.Services.AddScoped<IOrderService>(sp => sp.GetRequiredService<SupabaseOrderAndTrackingService>());
builder.Services.AddScoped<ITrackingService>(sp => sp.GetRequiredService<SupabaseOrderAndTrackingService>());
builder.Services.AddScoped<IWorkloadEstimatorService, SupabaseWorkloadEstimatorService>();
builder.Services.AddScoped<IPaymentWalletService, SupabasePaymentWalletService>();
builder.Services.AddScoped<ICatalogService, SupabaseCatalogService>();
builder.Services.AddScoped<IFabricCareAdvisorService, SupabaseFabricCareAdvisorService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

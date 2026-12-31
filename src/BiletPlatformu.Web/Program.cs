using System.Globalization;
using BiletPlatformu.Application.Etkinlikler;
using BiletPlatformu.Infrastructure;
using BiletPlatformu.Infrastructure.Veritabani;
using BiletPlatformu.Web.Components;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("tr-TR");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<EtkinlikServisi>();
builder.Services.AltyapiyiEkle(
    builder.Configuration.GetConnectionString("Bilet")
    ?? throw new InvalidOperationException("'Bilet' bağlantı metni tanımlı değil."));

var app = builder.Build();

await using (var kapsam = app.Services.CreateAsyncScope())
    await kapsam.ServiceProvider.GetRequiredService<VeritabaniHazirlayici>().HazirlaAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

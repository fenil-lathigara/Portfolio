using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

var portValue = Environment.GetEnvironmentVariable("PORT");
var hasContainerPort = int.TryParse(portValue, out var portNumber) && portNumber is > 0 and <= 65535;
if (hasContainerPort)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{portNumber}");
}

var configuredUrls = builder.Configuration["ASPNETCORE_URLS"] ?? string.Empty;
var httpsConfigured = configuredUrls.Contains("https://", StringComparison.OrdinalIgnoreCase);

builder.Services.AddControllersWithViews();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (!hasContainerPort && httpsConfigured)
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

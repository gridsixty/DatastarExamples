using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    // Cloudflare redirects HTTP to HTTPS. Doing it here would break the server's deploy check, which uses plain HTTP.
}

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/javascript"
});

app.UseRouting();
app.UseAuthorization();

// The deploy workflow passes the commit in at build time and checks this page to confirm what is running
var version = typeof(Program).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
var commit = version.Contains('+') ? version[(version.IndexOf('+') + 1)..] : "unknown";
app.MapGet("/healthz", (HttpResponse response) =>
{
    response.Headers.CacheControl = "no-store";
    return commit;
});

// Add attribute routing before conventional routes
app.MapControllers();

app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");

app.Run();
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using KuaforSistemi.Web.Data;
using KuaforSistemi.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Authentication Services
builder.Services.AddScoped<IAuthStateService, AuthStateService>();
builder.Services.AddScoped<AuthTokenHandler>();

// HttpClient configuration with JWT token handler
builder.Services.AddHttpClient("KuaforSistemiAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetConnectionString("ApiBaseUrl") ?? "https://localhost:7001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.AddHttpMessageHandler<AuthTokenHandler>();

// API Services
builder.Services.AddScoped<IUrunApiService, UrunApiService>();
builder.Services.AddScoped<IKategoriApiService, KategoriApiService>();
builder.Services.AddScoped<IMarkaApiService, MarkaApiService>();
builder.Services.AddScoped<IAuthApiService, AuthApiService>();
builder.Services.AddScoped<ISepetApiService, SepetApiService>();

// Remove old weather service
// builder.Services.AddSingleton<WeatherForecastService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

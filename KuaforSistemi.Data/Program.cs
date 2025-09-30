using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using KuaforSistemi.Data.Context;

var builder = Host.CreateApplicationBuilder(args);

// Configuration
var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("DefaultConnection");

// Add DbContext
builder.Services.AddDbContext<KuaforSistemiDbContext>(options =>
    options.UseSqlServer(connectionString));

var host = builder.Build();
host.Run();

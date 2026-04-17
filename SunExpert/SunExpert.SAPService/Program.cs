using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SunExpert.Logistics.Repository.UoW;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.SAPService.Models;
using SunExpert.SAPService.Services;
using System;

var builder = WebApplication.CreateBuilder(args);

// Leer configuración de Kestrel desde appsettings.json
var kestrelConfig = builder.Configuration.GetSection("Kestrel:Endpoints");
var httpUrl = kestrelConfig["Http:Url"];
var httpsUrl = kestrelConfig["Https:Url"];

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    if (!string.IsNullOrEmpty(httpUrl) && Uri.TryCreate(httpUrl, UriKind.Absolute, out var httpUri))
    {
        serverOptions.ListenAnyIP(httpUri.Port);
    }

    if (!string.IsNullOrEmpty(httpsUrl) && Uri.TryCreate(httpsUrl, UriKind.Absolute, out var httpsUri))
    {
        serverOptions.ListenAnyIP(httpsUri.Port, listenOptions => listenOptions.UseHttps());
    }
});
builder.Services.Configure<SAPConfig>(builder.Configuration.GetSection("SAPConfig"));

builder.Services.AddSingleton<SAPServices>();
builder.Services.AddSingleton<ILogisticsUoW, LogisticsUoW>();
builder.Services.AddSingleton<SAPOutboundService>();




builder.Services.AddControllers();

var app = builder.Build();

//app.UseHttpsRedirection(); // Redirige HTTP a HTTPS automáticamente
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();

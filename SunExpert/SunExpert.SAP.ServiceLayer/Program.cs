using System.Net;
using System.Net.Http;
using SunExpert.SAP.ServiceLayer.Models;

var builder = WebApplication.CreateBuilder(args);

// Configurar HttpClient con un handler que ignora la validación del certificado
builder.Services.AddHttpClient("SapClient")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

builder.Services.Configure<SapServiceLayerSettings>(
builder.Configuration.GetSection("SapServiceLayer"));

// Agregar servicios
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configurar el pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
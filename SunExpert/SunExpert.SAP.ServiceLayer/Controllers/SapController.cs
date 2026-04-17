using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SunExpert.SAP.ServiceLayer.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class SapController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public SapController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
    }

    [HttpPost("Demo")]
    public IActionResult LoginToSapDemo()
    {
        return Ok(new { message = "Bienvenido a SAP" });
    }
}
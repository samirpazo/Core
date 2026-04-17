using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SunExpert.SAP.ServiceLayer.Helpers;
using SunExpert.SAP.ServiceLayer.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class ItemsController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public ItemsController(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
        _baseUrl = sapOptions.Value.BaseUrl;
    }

    [HttpGet("Items")]
    public async Task<IActionResult> Items_Get(string ItemCode, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            string url = $"{_baseUrl}/Items('{ItemCode}')?$select=InventoryUOM, ItemCode, ItemName";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Cookie", $"B1SESSION={sessionID}");

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                return Ok(responseData);
            }
            else
            {
                var errorResponse = await response.Content.ReadAsStringAsync();

                var helper = new ErrorHelper("Resources/errors.json");
                var userFriendlyMessage = helper.GetMessageFromException(errorResponse);

                if (userFriendlyMessage == helper.GetDefaultMessage())
                {
                    return StatusCode((int)response.StatusCode, new { userFriendlyMessage, error = errorResponse });
                }
                else
                {
                    return StatusCode((int)response.StatusCode, userFriendlyMessage);
                }
            }
        }
        catch (Exception e)
        {
            var baseMessage = e.GetBaseException().Message;

            var helper = new ErrorHelper("Resources/errors.json");
            var userFriendlyMessage = helper.GetMessageFromException(baseMessage);

            if (userFriendlyMessage == helper.GetDefaultMessage())
            {
                return BadRequest(new { userFriendlyMessage, error = baseMessage });
            }
            else
            {
                return BadRequest(userFriendlyMessage);
            }
        }
    }
}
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
public class InventoryGenEntries2Controller : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public InventoryGenEntries2Controller(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
        _baseUrl = sapOptions.Value.BaseUrl;
    }

    [HttpPost("InventoryGenEntries")]
    public async Task<IActionResult> InventoryGenEntries([FromBody] PurchaseDeliveryNote2 sapPayload, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (sapPayload == null)
            {
                return BadRequest(new
                {
                    error = "El objeto sapPayload es nulo.",
                    receivedPayload = sapPayload
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(sapPayload), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/InventoryGenEntries");
            request.Headers.TryAddWithoutValidation("Cookie", $"B1SESSION={sessionID}");
            request.Content = jsonContent;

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


    [HttpGet("List")]
    public async Task<IActionResult> InventoryGenEntries_Get(
    [FromQuery] int? DocEntry,
    [FromQuery] string sessionID,
    [FromQuery] string select = null,
    [FromQuery] string filter = null,
    [FromQuery] int? top = null)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            string url;

            if (DocEntry.HasValue && DocEntry > 0)
            {
                url = $"{_baseUrl}/InventoryGenEntries({DocEntry})";
                if (!string.IsNullOrEmpty(select))
                {
                    url += $"?$select={Uri.EscapeDataString(select)}";
                }
            }
            else
            {
                url = $"{_baseUrl}/InventoryGenEntries";
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(filter))
                {
                    // No codificar el filtro - SAP Service Layer lo espera sin codificar
                    queryParams.Add($"$filter={filter}");
                }

                if (!string.IsNullOrEmpty(select))
                {
                    queryParams.Add($"$select={Uri.EscapeDataString(select)}");
                }

                if (top.HasValue && top > 0)
                {
                    queryParams.Add($"$top={top}");
                }

                if (queryParams.Any())
                {
                    url += "?" + string.Join("&", queryParams);
                }
            }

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
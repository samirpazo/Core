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
public class ProductionOrdersController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public ProductionOrdersController(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
        _baseUrl = sapOptions.Value.BaseUrl;
    }

    [HttpGet("ProductionOrders")]
    public async Task<IActionResult> ProductionOrders_Get(int UwoOrderProductionID, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            string url = $"{_baseUrl}/ProductionOrders?$filter=DocumentNumber eq {UwoOrderProductionID}";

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

    [HttpPost("ProductionOrders")]
    public async Task<IActionResult> ProductionOrders_Post(ProductionOrders orders, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (orders == null)
            {
                return BadRequest(new
                {
                    error = "El objeto orders es nulo.",
                    receivedPayload = orders
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(orders), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/ProductionOrders");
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

    [HttpPatch("ProductionOrders")]
    public async Task<IActionResult> ProductionOrders_Pach(ProductionOrders2 orders, int AbsoluteEntry, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (orders == null)
            {
                return BadRequest(new
                {
                    error = "El objeto orders es nulo.",
                    receivedPayload = orders
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(orders), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Patch, $"{_baseUrl}/ProductionOrders({AbsoluteEntry})");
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

    [HttpPatch("ProductionOrders2")]
    public async Task<IActionResult> ProductionOrders_Pach2(ProductionOrders3 orders, int AbsoluteEntry, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (orders == null)
            {
                return BadRequest(new
                {
                    error = "El objeto orders es nulo.",
                    receivedPayload = orders
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(orders), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Patch, $"{_baseUrl}/ProductionOrders({AbsoluteEntry})");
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
    public async Task<IActionResult> ProductionOrders_Get(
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

            // Si se proporciona DocEntry, buscar por ID específico
            if (DocEntry.HasValue && DocEntry > 0)
            {
                url = $"{_baseUrl}/ProductionOrders({DocEntry})";

                if (!string.IsNullOrEmpty(select))
                {
                    url += $"?$select={select}";
                }
            }
            // Si no, usar filtros OData
            else
            {
                url = $"{_baseUrl}/ProductionOrders";
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(filter))
                {
                    queryParams.Add($"$filter={filter}");
                }

                if (!string.IsNullOrEmpty(select))
                {
                    queryParams.Add($"$select={select}");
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
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SunExpert.SAP.ServiceLayer.Helpers;
using SunExpert.SAP.ServiceLayer.Models;
using System.Text;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public OrdersController(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
        _baseUrl = sapOptions.Value.BaseUrl;
    }

    [HttpPost("Orders")]
    public async Task<IActionResult> Orders([FromBody] CreateOrders order, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (order == null)
            {
                return BadRequest(new
                {
                    error = "El objeto order es nulo.",
                    receivedPayload = order
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(order), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/Orders");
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

    [HttpPatch("Update")]
    public async Task<IActionResult> Update([FromBody] Orders order, [FromQuery] string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");

            if (order == null)
            {
                return BadRequest(new
                {
                    error = "El objeto order es nulo.",
                    receivedPayload = order
                });
            }

            if (order.DocEntry <= 0)
                return BadRequest("DocEntry es obligatorio para editar una OV.");

            // Serializamos el cuerpo tal cual lo recibimos (PATCH parcial)
            var json = JsonConvert.SerializeObject(order,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

            var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"{_baseUrl}/Orders({order.DocEntry})";

            using var request = new HttpRequestMessage(new HttpMethod("PATCH"), url);
            request.Headers.TryAddWithoutValidation("Cookie", $"B1SESSION={sessionID}");
            request.Content = jsonContent;

            var response = await _httpClient.SendAsync(request);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                return Ok(responseData);
            }
            else
            {
                var helper = new ErrorHelper("Resources/errors.json");
                var userFriendlyMessage = helper.GetMessageFromException(responseBody);

                if (userFriendlyMessage == helper.GetDefaultMessage())
                    return StatusCode((int)response.StatusCode, new { userFriendlyMessage, error = responseBody });
                else
                    return StatusCode((int)response.StatusCode, userFriendlyMessage);
            }
        }
        catch (Exception e)
        {
            var baseMessage = e.GetBaseException().Message;

            var helper = new ErrorHelper("Resources/errors.json");
            var userFriendlyMessage = helper.GetMessageFromException(baseMessage);

            if (userFriendlyMessage == helper.GetDefaultMessage())
                return BadRequest(new { userFriendlyMessage, error = baseMessage });
            else
                return BadRequest(userFriendlyMessage);
        }
    }

    [HttpPost("Prueba")]
    public IActionResult LoginToSapDemo()
    {
        return Ok(new { message = "Ordenes de Venta" });
    }
}


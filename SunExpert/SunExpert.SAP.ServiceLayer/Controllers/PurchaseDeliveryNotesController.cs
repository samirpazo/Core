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
public class PurchaseDeliveryNotesController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public PurchaseDeliveryNotesController(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
        _baseUrl = sapOptions.Value.BaseUrl;
    }

    [HttpPost("PurchaseDeliveryNotesAlb")]
    public async Task<IActionResult> PurchaseDeliveryNotesAlb_Set([FromBody] PurchaseDeliveryNotesAlb sapPayload, string sessionID)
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

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/PurchaseDeliveryNotes");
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

    [HttpPost("PurchaseDeliveryNotes")]
    public async Task<IActionResult> PurchaseDeliveryNotes_Set([FromBody] PurchaseDeliveryNote sapPayload, string sessionID)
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

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/PurchaseDeliveryNotes");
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

    [HttpPost("PurchaseDeliveryNotesCancel")]
    public async Task<IActionResult> PurchaseDeliveryNotes_Cancel(int? DocEntry, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (DocEntry <= 0 && DocEntry == null)
            {
                return BadRequest("DocEntry debe ser un valor válido.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/PurchaseDeliveryNotes({DocEntry})/Cancel");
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

    [HttpGet("PurchaseDeliveryNotes")]
    public async Task<IActionResult> PurchaseDeliveryNotes_Get(int id, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            string url = $"{_baseUrl}/PurchaseDeliveryNotes({id})";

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
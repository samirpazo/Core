using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SunExpert.SAP.ServiceLayer.Helpers;
using SunExpert.SAP.ServiceLayer.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class PurchaseInvoicesController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public PurchaseInvoicesController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("SapClient");
    }

    [HttpPost("PurchaseInvoices")]
    public async Task<IActionResult> PurchaseInvoices([FromBody] PurchaseInvoices purchaseInvoices, string sessionID)
    {
        try
        {
            if (string.IsNullOrEmpty(sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            if (purchaseInvoices == null)
            {
                return BadRequest(new
                {
                    error = "El objeto purchaseInvoices es nulo.",
                    receivedPayload = purchaseInvoices
                });
            }

            var jsonContent = new StringContent(JsonConvert.SerializeObject(purchaseInvoices), Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://ecs-5d17-0002:50000/b1s/v1/PurchaseInvoices");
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
}

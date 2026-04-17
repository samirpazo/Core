using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SunExpert.SAP.ServiceLayer.Helpers;
using SunExpert.SAP.ServiceLayer.Models;
using System.Text;

namespace SunExpert.SAP.ServiceLayer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InventoryGenExitsController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public InventoryGenExitsController(IHttpClientFactory httpClientFactory, IOptions<SapServiceLayerSettings> sapOptions)
        {
            _httpClient = httpClientFactory.CreateClient("SapClient");
            _baseUrl = sapOptions.Value.BaseUrl;
        }

        [HttpPost("InventoryGenExits")]
        public async Task<IActionResult> Post(InventoryGenExits genExits, string sessionID)
        {
            try
            {
                if (string.IsNullOrEmpty(sessionID))
                {
                    return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
                }

                if (genExits == null)
                {
                    return BadRequest(new
                    {
                        error = "El objeto orders es nulo.",
                        receivedPayload = genExits
                    });
                }

                var jsonContent = new StringContent(JsonConvert.SerializeObject(genExits), Encoding.UTF8, "application/json");

                using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/InventoryGenExits");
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
}

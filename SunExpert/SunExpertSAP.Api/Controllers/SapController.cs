using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

[ApiController]
[Route("[controller]")]
public class SapController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private static string _sessionID = ""; // Guardamos el SessionID aquí

    public SapController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // 🔹 1️⃣ Login a SAP y guardar SessionID
    [HttpPost("sapLoginNew")]
    public async Task<IActionResult> LoginToSap(int requestID)
    {
        try
        {
            var loginData = new
            {
                CompanyDB = "SBO_SUNS",
                UserName = "manager",
                Password = "Sun$h1n3*7"
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://ecs-5d17-0002:50000/b1s/v1/Login", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                var responseJson = JsonConvert.DeserializeObject<dynamic>(responseData);

                _sessionID = responseJson.SessionId; // Guardamos el SessionID

                return Ok(new { message = "Login exitoso", sessionID = _sessionID });
            }
            else
            {
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
            }
        }
        catch (Exception e)
        {
            return BadRequest(e.GetBaseException().Message);
        }
    }

    // 🔹 2️⃣ Cargar datos en SAP usando el SessionID
    [HttpPost("loadSapNew")]
    public async Task<IActionResult> LoadSap(int requestID)
    {
        try
        {
            if (string.IsNullOrEmpty(_sessionID))
            {
                return Unauthorized("No hay sesión activa en SAP. Realiza login primero.");
            }

            var sapPayload = new
            {
                DocDate = "2024-11-14",
                CardCode = "PP00003604600",
                Comments = "Descripción del documento 2",
                JournalMemo = "Nota en el diario 2",
                U_SUN_REQID = 4444,
                DocumentLines = new[]
                {
                    new
                    {
                        U_SUN_REQID = 4444,
                        ItemCode = "F01102",
                        Quantity = 20,
                        WarehouseCode = "20",
                        TaxCode = "EXE_IGV",
                        UnitPrice = "500",
                        BatchNumbers = new[]
                        {
                            new
                            {
                                BatchNumber = "BATCH2024-002",
                                Quantity = 20
                            }
                        },
                        UserFields = new
                        {
                            U_SYP_PROCEDENCIA = "I"
                        }
                    }
                }
            };

            string jsonPayload = JsonConvert.SerializeObject(sapPayload);

            _httpClient.DefaultRequestHeaders.Add("Cookie", $"B1SESSION={_sessionID}");

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://ecs-5d17-0002:50000/b1s/v1/PurchaseDeliveryNotes", content);

            if (response.IsSuccessStatusCode)
            {
                return Ok("Documento creado en SAP correctamente.");
            }
            else
            {
                return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
            }
        }
        catch (Exception e)
        {
            return BadRequest(e.GetBaseException().Message);
        }
    }
}
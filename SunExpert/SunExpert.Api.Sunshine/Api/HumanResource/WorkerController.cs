using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/worker")]
    public class WorkerController : BaseApiController
    {
        private readonly IHumanResourceService _humanResourceService;

        private static readonly string ApiBaseUrlBiometric = ConfigurationManager.AppSettings["FINGER_PRINT_API_BASEURL"];

        // Constructor
        public WorkerController(IHumanResourceService humanResourceService)
        {
            _humanResourceService = humanResourceService;
        }

        // Método para buscar trabajadores por lista
        [HttpPost]
        [Route("workerce")]
        public IHttpActionResult HmnWorkerCEByList(string search, byte typepayroll, int requestID)
        {
            try
            {
                if (!string.IsNullOrEmpty(search))
                {
                    List<HmnWorkerCE> data = _humanResourceService.HmnWorkerCEByList(search, typepayroll);
                    return Ok(data);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Método para paginación de datos
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnAdminitionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter data = _humanResourceService.HmnWorkerByPagination(dtr);
                    return Ok(data);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnWorkert_Save([FromBody] HmnWorkert wkr, int requestID)
        {
            try
            {
                if (wkr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int response = _humanResourceService.HmnWorkert_Save(wkr, requestID);

                        return Ok(new { requestID = response });

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("workerByNtpID")]
        //  [Authorize]
        public IHttpActionResult HmnWorkertByNtpID(int NtpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnWorkertCE dta = _humanResourceService.HmnWorkertByNtpID(NtpID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("BankAccountCorrelative")]
        //  [Authorize]
        public IHttpActionResult BankAccountCorrelative( int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    string dta = _humanResourceService.BankAccountCorrelative();
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        // Método para conectar a biometricos

        private const int PingTimeout = 1000; // Timeout para el ping (1 segundo)

        // Método para hacer ping y comprobar la disponibilidad del dispositivo
        #region
        private bool IsDeviceReachable(string ipAddress)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(ipAddress, PingTimeout);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error al hacer ping al dispositivo {ipAddress}: {ex.Message}");
                throw ex;
            }
        }
        #endregion
        #region Conectar con biometrico
        [HttpPost]
        [Route("connectFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerConnectFingerPrint(string dataIP, int dataPort, byte dataType, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (!IsDeviceReachable(dataIP))
                {
                    return BadRequest($"El dispositivo {dataIP} no está disponible.");
                }
                if (usrCurrent == requestID)
                {

                    using (var httpClient = new HttpClient())
                    {
                        string apiUrl = $"{ApiBaseUrlBiometric}connect";

                        var requestData = new
                        {
                            IPAddress = dataIP,
                            Port = dataPort,
                            Type = dataType
                        };
                        string jsonContent = JsonConvert.SerializeObject(requestData);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            bool isConnect = responseObject["success"].Value;
                            if (isConnect)
                            {
                                bool obj = _humanResourceService.HmnBiometricEquipment_HmnBiometricEquipmentByIP(dataIP, usrCurrent, true);

                                return Ok(responseObject); // Retornar la respuesta de la API
                            }
                            else
                            {
                                bool obj = _humanResourceService.HmnBiometricEquipment_HmnBiometricEquipmentByIP(dataIP, usrCurrent, false);
                                return Ok(obj);

                            }
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        #endregion
        #region Desconectar
        [HttpPost]
        [Route("disconnectFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerDisconnectFingerPrint(string dataIP, int dataPort, byte dataType, int requestID)
        {
            int usrCurrent = GetCurrentUserId(HttpContext.Current);
            if (!IsDeviceReachable(dataIP))
            {
                return BadRequest($"El dispositivo {dataIP} no está disponible.");
            }
            else
            {
                try
                {
                    if (usrCurrent == requestID)
                    {
                        using (var httpClient = new HttpClient())
                        {
                            string apiUrl = $"{ApiBaseUrlBiometric}disconnect";

                            var requestData = new
                            {
                                IPAddress = dataIP,
                                Port = dataPort,
                                Type = dataType
                            };

                            string jsonContent = JsonConvert.SerializeObject(requestData);
                            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                            HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                            if (response.IsSuccessStatusCode)
                            {
                                string responseData = await response.Content.ReadAsStringAsync();
                                var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                                bool resp = _humanResourceService.HmnBiometricEquipment_HmnBiometricEquipmentByIP(dataIP, usrCurrent, false);
                                return Ok(responseObject);
                            }
                            else
                            {
                                return BadRequest($"Error en la API: {response.StatusCode}");
                            }
                        }
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }
            }
        }
        #endregion
        #region
        [HttpPost]
        [Route("addUserFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerAddUserFingerPrint(byte dataType, int MachineNumber, string EnrollNumber, string Name, string Password, int Privilege, bool Enabled, int requestID)
        {
            try
            {
                // Obtener ID del usuario actual
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    using (var httpClient = new HttpClient())
                    {
                        string apiUrl = $"{ApiBaseUrlBiometric}addUser";

                        var requestData = new
                        {
                            MachineNumber = MachineNumber,
                            EnrollNumber = EnrollNumber,
                            Name = Name,
                            Password = Password,
                            Privilege = Privilege,
                            Enabled = Enabled,
                            type = dataType
                        };

                        string jsonContent = JsonConvert.SerializeObject(requestData);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            return Ok(responseObject);
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region añadir huellas
        [HttpPost]
        [Route("addFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerAddFingerPrint(Object data, int requestID)
            {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    using (var httpClient = new HttpClient())
                    {
                        string apiUrl = $"{ApiBaseUrlBiometric}addFingerPrint";

                        // Serializar los datos a JSON
                        string jsonContent = JsonConvert.SerializeObject(data);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            return Ok(responseObject);
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region Eliminar usuario
        [HttpPost]
        [Route("deleteUserFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerDeleteUserFingerPrint(int type, int MachineNumber, string EnrollNumber, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    using (var httpClient = new HttpClient())
                    {
                        string apiUrl = $"{ApiBaseUrlBiometric}delete";

                        var requestData = new
                        {
                            MachineNumber = MachineNumber,
                            EnrollNumber = EnrollNumber,
                            type = type
                        };

                        string jsonContent = JsonConvert.SerializeObject(requestData);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            return Ok(responseObject);
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region Reconectar
        [HttpPost]
        [Route("reconectFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerReconnectFingerPrint(string dataIP, int dataPort, byte dataType, int requestID)
        {
            int usrCurrent = GetCurrentUserId(HttpContext.Current);
            if (!IsDeviceReachable(dataIP))
            {
                return BadRequest($"El dispositivo {dataIP} no está disponible.");
            }
            try
            {
                if (usrCurrent == requestID)
                {
                    using (var httpClient = new HttpClient())
                    {
                        // Configurar la URL de tu API
                        string apiUrl = $"{ApiBaseUrlBiometric}reconnect";
                        // Preparar los datos para enviar a la API
                        var requestData = new
                        {
                            IPAddress = dataIP,
                            Port = dataPort,
                            Type = dataType
                        };
                        // Serializar los datos a JSON
                        string jsonContent = JsonConvert.SerializeObject(requestData);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                        // Hacer la solicitud POST a la API externa
                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);
                        // Verificar la respuesta de la API
                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            return Ok(responseObject);
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region sacar huellas del dispositivo
        [HttpPost]
        [Route("listFingerPrintUserInBiometric")]
        public async Task<IHttpActionResult> HmnWorkerListFingerPrintUserInBiometric(int type, string WrkID, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    using (var httpClient = new HttpClient())
                    {
                        string apiUrl = $"{ApiBaseUrlBiometric}listFingerPrintUserInBiometric";
                        var requestData = new
                        {
                            type = type,
                            WrkID = WrkID
                        };
                        string jsonContent = JsonConvert.SerializeObject(requestData);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);
                        if (response.IsSuccessStatusCode)
                        {
                            string responseData = await response.Content.ReadAsStringAsync();
                            var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                            return Ok(responseObject);
                        }
                        else
                        {
                            return BadRequest($"Error en la API: {response.StatusCode}");
                        }
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region añadir huella remota
        [HttpPost]
        [Route("readFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerReadFingerPrint(int type, int machineNumber, string wrkID, int finger, int requestID)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    // URL de la API
                    string apiUrl = $"{ApiBaseUrlBiometric}readFingerPrint";
                    var requestData = new
                    {
                        type = type,
                        dwMachineNumber = machineNumber,
                        dwEnrollNumber = wrkID,
                        fingerIndex = finger
                    };

                    string jsonContent = JsonConvert.SerializeObject(requestData);

                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Hacer la solicitud POST a la API
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    // Esperar la respuesta de la API
                    if (response.IsSuccessStatusCode)
                    {
                        // Aquí puedes verificar si la huella fue registrada correctamente según lo que te devuelva la API
                        string responseData = await response.Content.ReadAsStringAsync();
                        var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                        return Ok(responseObject);
                    }
                    else
                    {
                        // Si la respuesta no es exitosa, devolver error
                        return BadRequest($"Error en la API: {response.StatusCode}");
                    }
                }
            }
            catch (Exception e)
            {
                // Si ocurre un error al hacer la petición
                return BadRequest($"Error: {e.Message}");
            }
        }
        #endregion

        #region eliminar huella
        [HttpPost]
        [Route("deleteFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerDeleteFingerPrint(int type, int machineNumber, string wrkID, int finger, int requestID)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    // URL de la API
                    string apiUrl = $"{ApiBaseUrlBiometric}deleteFingerPrint";
                    var requestData = new
                    {
                        type = type,
                        dwMachineNumber = machineNumber,
                        dwEnrollNumber = wrkID,
                        fingerIndex = finger
                    };

                    string jsonContent = JsonConvert.SerializeObject(requestData);

                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Hacer la solicitud POST a la API
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    // Esperar la respuesta de la API
                    if (response.IsSuccessStatusCode)
                    {
                        // Si la respuesta es exitosa, leer los datos
                        string responseData = await response.Content.ReadAsStringAsync();
                        var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                        return Ok(responseObject);
                    }
                    else
                    {
                        // Si la respuesta no es exitosa, devolver error
                        return BadRequest($"Error en la API: {response.StatusCode}");
                    }
                }
            }
            catch (Exception e)
            {
                // Si ocurre un error al hacer la petición
                return BadRequest($"Error: {e.Message}");
            }
        }
        #endregion

        #region obtener huella del reloj
        [HttpPost]
        [Route("getFingerPrint")]
        public async Task<IHttpActionResult> HmnWorkerGetFingerPrint(int type, int machineNumber, string wrkID, int finger, int requestID)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    // URL de la API
                    string apiUrl = $"{ApiBaseUrlBiometric}getFingerPrint";
                    var requestData = new
                    {
                        type = type,
                        dwMachineNumber = machineNumber,
                        dwEnrollNumber = wrkID,
                        fingerIndex = finger
                    };
                    string jsonContent = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    // Hacer la solicitud POST a la API
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);
                    // Esperar la respuesta de la API
                    if (response.IsSuccessStatusCode)
                    {
                        // Si la respuesta es exitosa, leer los datos
                        string responseData = await response.Content.ReadAsStringAsync();
                        var responseObject = JsonConvert.DeserializeObject<dynamic>(responseData);
                        return Ok(responseObject);
                    }
                    else
                    {
                        // Si la respuesta no es exitosa, devolver error
                        return BadRequest($"Error en la API: {response.StatusCode}");
                    }
                }
            }
            catch (Exception e)
            {
                // Si ocurre un error al hacer la petición
                return BadRequest($"Error: {e.Message}");
            }
        }
        #endregion

        #region guardar huella
        [HttpPost]
        [Route("saveFingerPrint")]
        public IHttpActionResult HmnWorkerSaveFingerPrint([FromBody] HmnWorkerFingerprint workerFingerprint, string datatemp, int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    workerFingerprint.NtpValue = datatemp;
                    workerFingerprint.UsrCreateID = requestID;
                    _humanResourceService.HmnWorkerFingerprint_S(workerFingerprint, requestID);
                    return Ok(new { success = true });
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                // Si ocurre un error al hacer la petición
                return BadRequest($"Error: {e.Message}");
            }
        }
        #endregion

        #region HmnWorkerCE_DetailByWkrID
        [HttpPost]
        [Route("detailByWkrID")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerCE_DetailByWkrID(int WkrID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnAdmonitionCE dta = _humanResourceService.HmnWorkerCE_DetailByWkrID(WkrID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region HmnWorkerCE_DetailByNtpID
        [HttpPost]
        [Route("DetailByNtpID")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerCE_DetailByNtpID(int NtpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnAdmonitionCE dta = _humanResourceService.HmnWorkerCE_DetailByNtpID(NtpID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region HmnWorkerCE_ScheduleByWkrID
        [HttpPost]
        [Route("ScheduleByWkrID")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerCE_ScheduleByWkrID(int WkrID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnScheduleWorkerDetailCE dta = _humanResourceService.HmnWorkerCE_ScheduleByWkrID(WkrID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}
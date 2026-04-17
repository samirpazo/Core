using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using libzkfpcsharp;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.Service;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Runtime.InteropServices;
using System.Text;
using System.Net;


namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/hmnAgreement")]
    [Authorize]
    public class HmnAgreementController : BaseApiController
    {
        private readonly IHumanResourceService _humanResourceService;
        private IHttpActionResult status;

        // Handles for fingerprint device and database
        IntPtr mDevHandle = IntPtr.Zero;
        IntPtr mDBHandle = IntPtr.Zero;
        private byte[] FPBuffer;
        byte[] CapTmp = new byte[2048];
        private int cbCapTmp = 2048;
        private bool bIsTimeToDie = false;
        byte[][] RegTmps = new byte[3][];
        private int mfpWidth = 0;
        private int mfpHeight = 0;
        byte[] RegTmp = new byte[2048];
        HmnWorkerFingerprintTemp Listobj;
        int requestI;
        Thread captureThread = null;

        public class FingerprintResponse
        {
            public bool success { get; set; }
            public string message { get; set; }
            public FingerprintData data { get; set; }
        }

        public class FingerprintData
        {
            public string template { get; set; }
            public string image { get; set; }
        }

        public HmnAgreementController(IHumanResourceService humanresourceService)
        {
            _humanResourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            var start = DateTime.Now;
            try
            {               
                if (dtr != null)
                {
                    var beforeSP = DateTime.Now;
                    //  HmnAccessSchedulingCE filter = dtr.GetFilter<HmnAccessRestrictionCE>();
                    DataTableAdapter dta = _humanResourceService.HmnAgreement_P(dtr);
                    var afterSP = DateTime.Now;
                    System.Diagnostics.Debug.WriteLine($"Tiempo antes del SP: {(beforeSP - start).TotalMilliseconds} ms");
                    System.Diagnostics.Debug.WriteLine($"Tiempo del SP a retorno: {(afterSP - beforeSP).TotalMilliseconds} ms");
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");


            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [HttpPost]
        [Route("create")]
        public IHttpActionResult CreateWorker([FromBody] HmnWorkert prs, int usrID)
        {
            try
            {
                if (prs != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    int response = _humanResourceService.CreateWorkerInsert(prs, usrID);
                    return Ok(new { usrID = response });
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
        [Route("workerPerson")]
        //  [Authorize]
        public IHttpActionResult HmnworkerPersonCE_ByWkrID(int WkrID,int AgtID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnWorkertCE dta = _humanResourceService.HmnworkerPersonCE_ByWkrID(WkrID, AgtID);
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
        [Route("Positionlist")]
        public IHttpActionResult ListPosition(HmnPositionFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var model = _humanResourceService.HmnPosition_List(obj);
                        return Ok(model);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("contractByWkrID")]
        //  [Authorize]
        public IHttpActionResult HmnContractByWkrID(int WkrID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnAgreementCE dta = _humanResourceService.HmnContractByWkrID(WkrID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        //[HttpPost]
        //[Route("initializefingerprint")]
        //public async Task<IHttpActionResult> InitializeFingerprintDevice(HmnWorkerFingerprintTemp obj, int requestID)
        //{
        //    try
        //    {
        //        Listobj = obj; // inicialmente NtpValue le estoy pasando la IP
        //        int resp=0;
        //        HmnUserIPConfig rpt =_humanResourceService.HmnUserIPConfig_L(requestID);

        //        //string apiUrl = $"http://{Listobj.NtpValue}:5004/api/fingerprint/initializefingerprint";
        //        string apiUrl = $"http://{rpt.IpName}:5004/api/fingerprint/initializefingerprint";

        //        using (HttpClient client = new HttpClient())
        //        {
        //            client.DefaultRequestHeaders.Add("Accept", "application/json");
        //            var content = new StringContent(""); // El contenido está vacío

        //            HttpResponseMessage response = await client.PostAsync(apiUrl, content);
        //            if (response.IsSuccessStatusCode)
        //            {
        //                // Leer la respuesta (supongo que la respuesta también es JSON)
        //                string responseData = await response.Content.ReadAsStringAsync();

        //                var responseObject = JsonConvert.DeserializeObject<FingerprintResponse>(responseData);
        //                if (responseObject.success)
        //                {
        //                    Listobj.NtpValue = responseObject.data; // Almacenar el valor de data en NtpValue
        //                    resp = _humanResourceService.HmnWorkerFingerprintTemp_S(Listobj, requestI);

        //                }
        //                // Aquí puedes retornar la respuesta o procesar los datos
        //                return Ok(resp);
        //            }
        //            else
        //            {
        //                return BadRequest("No se detecto el dispositivo");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Manejo de excepciones
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpPost]
        [Route("initializefingerprint")]
        public async Task<IHttpActionResult> InitializeFingerprintDevice(HmnWorkerFingerprintTemp obj, int requestID)
        {
            try
            {
                Listobj = obj; // Inicialmente, NtpValue contiene la IP
                HmnUserIPConfig rpt = _humanResourceService.HmnUserIPConfig_L(requestID);

                string apiUrl = $"http://{rpt.IpName}:5004/api/fingerprint/initializefingerprint";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    var content = new StringContent("{}", Encoding.UTF8, "application/json"); // Se envía un JSON vacío

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseData = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode || string.IsNullOrEmpty(responseData))
                    {
                        return StatusCode(HttpStatusCode.NoContent); // No manda mensaje
                    }

                    var responseObject = JsonConvert.DeserializeObject<FingerprintResponse>(responseData);
                    if (responseObject?.data == null)
                    {
                        return StatusCode(HttpStatusCode.NoContent); // Respuesta inválida
                    }


                    return Ok(new
                    {
                        success = true,
                        message = "Huella capturada exitosamente.",
                        data = new
                        {
                            template = responseObject.data.template,
                            image = responseObject.data.image
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("closefingerprint")]
        public async Task<IHttpActionResult> CloseFingerprintDevice(int requestID)
        {
            try
            {
                HmnUserIPConfig rpt = _humanResourceService.HmnUserIPConfig_L(requestID);
                string apiUrl = $"http://{rpt.IpName}:5004/api/fingerprint/CloseFingerprint";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.PostAsync(apiUrl, null);
                    string responseData = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return BadRequest($"Error en la API de huellas al cerrar: {response.StatusCode}");
                    }

                    return Ok(JsonConvert.DeserializeObject<dynamic>(responseData));
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        // Endpoint único para inicializar, capturar y retornar la huella en Base64
        [HttpPost]
        [Route("initializefingerprintttt")]
        public IHttpActionResult InitializeFingerprintDeviceeee(HmnWorkerFingerprintTemp obj, int requestID)
        {
            try
            {
                Listobj = obj;
                requestI = requestID;
                zkfp2.Terminate();
                int ret = zkfperrdef.ZKFP_ERR_OK;
                if ((ret = zkfp2.Init()) == zkfperrdef.ZKFP_ERR_OK)
                {
                    int nCount = zkfp2.GetDeviceCount();
                    if (nCount > 0)
                    {
                        ret = zkfp.ZKFP_ERR_OK;
                        if (IntPtr.Zero == (mDevHandle = zkfp2.OpenDevice(0)))
                        {
                            return BadRequest("Initialization failed.");

                        }
                        if (IntPtr.Zero == (mDBHandle = zkfp2.DBInit()))
                        {
                            zkfp2.CloseDevice(mDevHandle);
                            mDevHandle = IntPtr.Zero;
                            return BadRequest("BD failed.");
                        }


                        for (int i = 0; i < 3; i++)
                        {
                            RegTmps[i] = new byte[2048];
                        }
                        byte[] paramValue = new byte[4];
                        int size = 4;
                        zkfp2.GetParameters(mDevHandle, 1, paramValue, ref size);
                        zkfp2.ByteArray2Int(paramValue, ref mfpWidth);

                        size = 4;
                        zkfp2.GetParameters(mDevHandle, 2, paramValue, ref size);
                        zkfp2.ByteArray2Int(paramValue, ref mfpHeight);

                        FPBuffer = new byte[mfpWidth * mfpHeight];

                        captureThread = new Thread(new ThreadStart(CaptureFingerprintContinuously));
                        captureThread.IsBackground = true;
                        captureThread.Start();
                        bIsTimeToDie = false;
                        return Ok(new { success = false, message = "Listo. Coloca tu dedo en el lector de huellas." });
                    }
                    else
                    {
                        zkfp2.Terminate();
                        return BadRequest("dispositivos failed.");
                    }

                }
                else
                {
                    return BadRequest(" failed.");
                }


                // Inicializar dispositivo si no está abierto
                //if (mDevHandle == IntPtr.Zero)
                //{
                //    int ret = zkfp2.Init();
                //    if (ret != zkfperrdef.ZKFP_ERR_OK)
                //    {
                //        return BadRequest("Initialization failed.");
                //    }

                //    int nCount = zkfp2.GetDeviceCount();
                //    if (nCount > 0)
                //    {
                //         ret = zkfp.ZKFP_ERR_OK;
                //        if (IntPtr.Zero == (mDevHandle = zkfp2.OpenDevice(0)))
                //        {
                //            return BadRequest("OpenDevice fail");

                //        }
                //        if (IntPtr.Zero == (mDBHandle = zkfp2.DBInit()))
                //        {
                //            zkfp2.CloseDevice(mDevHandle);
                //            mDevHandle = IntPtr.Zero;
                //        }
                //        FPBuffer = new byte[mfpWidth * mfpHeight];
                //        int retCapture = zkfp2.AcquireFingerprint(mDevHandle, FPBuffer, CapTmp, ref cbCapTmp);
                //        if (retCapture != zkfp.ZKFP_ERR_OK)
                //        {
                //            return BadRequest("Failed to capture fingerprint.");
                //        }

                //        // Convertir huella a Base64
                //        string base64Fingerprint = Convert.ToBase64String(FPBuffer);

                //        return BadRequest("initialized.");
                //    }
                //    else
                //    {
                //        return BadRequest("No devices connected.");
                //    }
                //}
                //else
                //{
                //    return Ok("Device is already initialized.");
                //}

                //// Capturar huella
                //int retCapture = zkfp2.AcquireFingerprint(mDevHandle, FPBuffer, CapTmp, ref cbCapTmp);
                //if (retCapture != zkfp.ZKFP_ERR_OK)
                //{
                //    return BadRequest("Failed to capture fingerprint.");
                //}

                //// Convertir huella a Base64
                //string base64Fingerprint = Convert.ToBase64String(FPBuffer);

                //// Retornar la huella en Base64
                //return Ok(new { fingerprintBase64 = base64Fingerprint });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        //[HttpPost]
        //[Route("capturefingerprint")]
        //public IHttpActionResult CaptureFingerprint()
        //{
        //    try
        //    {
        //        // Verificar si el dispositivo está abierto
        //        if (mDevHandle == IntPtr.Zero)
        //        {
        //            return BadRequest("Device not initialized. Please initialize the device first.");
        //        }

        //        // Capturar huella
        //        int retCapture = zkfp2.AcquireFingerprint(mDevHandle, FPBuffer, CapTmp, ref cbCapTmp);
        //        if (retCapture != zkfp.ZKFP_ERR_OK)
        //        {
        //            return BadRequest("Failed to capture fingerprint.");
        //        }

        //        // Convertir huella a Base64
        //        string base64Fingerprint = Convert.ToBase64String(FPBuffer);

        //        // Retornar la huella en Base64
        //        return Ok(new { fingerprintBase64 = base64Fingerprint });
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}


        //// Cerrar dispositivo si está abierto
        //[HttpPost]
        //[Route("close")]
        //public IHttpActionResult CloseDevice()
        //{
        //    try
        //    {
        //        if (mDevHandle != IntPtr.Zero)
        //        {
        //            bIsTimeToDie = true;
        //            Thread.Sleep(1000); // Dar tiempo para terminar la captura antes de cerrar
        //            zkfp2.CloseDevice(mDevHandle);
        //            mDevHandle = IntPtr.Zero;
        //            return Ok("Device closed successfully.");
        //        }
        //        else
        //        {
        //            return BadRequest("Device is not open.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}
        // Para el hilo que se encargará de la captura continua

        //[HttpPost]
        //[Route("startfingerprintcapture")]
        //public IHttpActionResult StartFingerprintCapture()
        //{
        //    try
        //    {
        //        // Verificar si el dispositivo está abierto
        //        //if (mDevHandle == IntPtr.Zero)
        //        //{
        //        //    return BadRequest("Device not initialized. Please initialize the device first.");
        //        //}

        //        // Iniciar captura continua en un hilo separado
        //        if (captureThread == null || !captureThread.IsAlive)
        //        {
        //            for (int i = 0; i < 3; i++)
        //            {
        //                RegTmps[i] = new byte[2048];
        //            }
        //            byte[] paramValue = new byte[4];
        //            int size = 4;
        //            zkfp2.GetParameters(mDevHandle, 1, paramValue, ref size);
        //            zkfp2.ByteArray2Int(paramValue, ref mfpWidth);

        //            size = 4;
        //            zkfp2.GetParameters(mDevHandle, 2, paramValue, ref size);
        //            zkfp2.ByteArray2Int(paramValue, ref mfpHeight);

        //            FPBuffer = new byte[mfpWidth * mfpHeight];
        //            captureThread = new Thread(new ThreadStart(CaptureFingerprintContinuously));
        //            captureThread.IsBackground = true;
        //            captureThread.Start();
        //        }

        //        return Ok("Fingerprint capture started.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}

        private void CaptureFingerprintContinuously()
        {
            while (!bIsTimeToDie)  // Ejecutar continuamente
            {
                try
                {
                    // Capturar huella
                    int retCapture = zkfp2.AcquireFingerprint(mDevHandle, FPBuffer, CapTmp, ref cbCapTmp);
                    if (retCapture == zkfperrdef.ZKFP_ERR_OK)
                    {
                        // Convertir huella a Base64
                        string base64Fingerprint = Convert.ToBase64String(FPBuffer);
                        string base64Fingerprin = Convert.ToBase64String(CapTmp);
                        Listobj.NtpValue = base64Fingerprin;
                        Thread.Sleep(500); // Dar tiempo para terminar la captura antes de cerrar
                        bIsTimeToDie = true;
                        _humanResourceService.HmnWorkerFingerprintTemp_S(Listobj, requestI);

                        //captureThread.Join();
                        zkfp2.CloseDevice(mDevHandle);
                        mDevHandle = IntPtr.Zero;
                        zkfp2.Terminate();
                        break;
                        // Realizar una acción con la huella (por ejemplo, devolverla por una API)
                        // En este caso, guardarla en la base de datos, o enviarla a otro endpoint.
                        // Aquí simplemente estamos retornando la huella convertida a Base64.
                        // Esta lógica se puede modificar según tus necesidades.
                        // Ejemplo: Guardar en base de datos o enviar a un servicio externo.

                    }

                    // Esperar un momento antes de continuar (dependiendo de la frecuencia deseada)
                    Thread.Sleep(500); // Espera de medio segundo entre intentos (ajustable según sea necesario)
                }
                catch (Exception ex)
                {
                    // Manejar el error
                    Console.WriteLine("Error capturing fingerprint: " + ex.Message);
                    break;  // Romper el ciclo si hay un error.
                }
                finally
                {

                }
            }
        }

        [HttpPost]
        [Route("saveFingePrint")]
        public IHttpActionResult HmnWorkerFingerprint_S(HmnWorkerFingerprint obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _humanResourceService.HmnWorkerFingerprint_S(obj, requestID);
                    return Ok();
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
        [HttpPost]
        [Route("FingerprintTempByDni")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerFingerprintTemp_L(string document, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<HmnWorkerFingerprintTemp> dta = _humanResourceService.HmnWorkerFingerprintTemp_L(document);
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
        [Route("FingerprintByNtpID")]
        //  [Authorize]
        public IHttpActionResult HmnWorkerFingerprint_List(int NtpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<HmnWorkerFingerprint> dta = _humanResourceService.HmnWorkerFingerprint_List(NtpID);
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
        [Route("IPListByUsrID")]
        public IHttpActionResult HmnUserIPConfig_List(int UsrID, int requestID)
        {
            try
            {
                HmnUserIPConfig rpt = null;
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    rpt = _humanResourceService.HmnUserIPConfig_L(UsrID);
                    return Ok(rpt);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("saveUserIp")]
        public IHttpActionResult HmnUserIPConfig_S(HmnUserIPConfig obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                   int? rpt= _humanResourceService.HmnUserIPConfig_S(obj, requestID);
                   return Ok(rpt);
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
        [HttpPost]
        [Route("saveFingerTemp")]
        public IHttpActionResult HmnWorkerFingerprintTemp_Save(HmnWorkerFingerprintTemp obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    int resp = _humanResourceService.HmnWorkerFingerprintTemp_S(obj, requestI);
                    return Ok(resp);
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

        [HttpPost]
        [Route("SaveFingerprints")]
        public IHttpActionResult SaveFingerprints(List<HmnWorkerFingerprint> fingerprints, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    // Crear una lista para almacenar los resultados
                    List<int> results = new List<int>();

                    // Procesar cada huella recibida
                    foreach (var fingerprint in fingerprints)
                    {
                        // Si es necesario, puedes validar cada huella antes de guardarla
                        if ( fingerprint.WfpTypeFinger < 0 || fingerprint.WfpTypeFinger > 9)
                        {
                            continue; // Saltar huellas inválidas
                        }

                        // Crear el objeto para guardar en la base de datos
                        HmnWorkerFingerprint obj = new HmnWorkerFingerprint
                        {
                            //Dni = fingerprint.Dni,
                            WfpTypeFinger = fingerprint.WfpTypeFinger,
                            NtpValue = fingerprint.NtpValue,
                            NtpID = fingerprint.NtpID,
                            UsrCreateID = requestID,
                            SecStatus = fingerprint.SecStatus
                        };

                        // Guardar la huella
                        _humanResourceService.HmnWorkerFingerprint_S(obj, requestID);
                        //int resp = humanResourceService.SaveWorkerFingerprint(obj, requestID);
                        //results.Add(resp);


                    }

                    return Ok();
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

        [HttpPost]
        [Route("searchContract")]
        public IHttpActionResult HmnAgreement_PI(int AgtID, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanResourceService.HmnAgreement_PI(AgtID));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("savePrint")]
        public IHttpActionResult HmnAgreement_SaveI(HmnContractPrinted obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanResourceService.HmnAgreement_SaveI(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
    }
}

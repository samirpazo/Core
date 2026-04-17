using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using System.Data;
namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnBiometricWorker")]
    public class HmnBiometricWorkerController : BaseApiController
    {
        private IHumanResourceService _humanresourceService;

        public HmnBiometricWorkerController(IHumanResourceService _humanresourceService)
        {
            this._humanresourceService = _humanresourceService;
        }

        #region HmnBiometricWorker_P
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnBiometricWorker_P([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnBiometricWorker_P(dtr);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion

        #region listWorkersByBiometric
        [HttpGet]
        [Route("listWorkersByBiometric")]
        public IHttpActionResult HmnBiometricWorker_listWorkersByBiometricP(int BieID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnBiometricWorker_listWorkersByBiometric(BieID);
                        return Ok(dta);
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
        #endregion

        #region HmnBiometricWorker_S
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnBiometricWorker_S(HmnBiometricWorker obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnBiometricWorker_S(obj);
                        return Ok();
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
        #endregion

        #region ChangeStatusBiometricWorker
        [HttpPost]
        [Route("changeStatusBiometricWorker")]
        public IHttpActionResult ChangeStatusBiometricWorker(HmnBiometricWorker obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        bool rpta= _humanresourceService.HmnBiometricWorker_ChangeStatusBiometricWorker(obj.WkrID,obj.BieID,requestID);
                        return Ok(new { success = rpta });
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
        #endregion

        #region AddBiometricWorker
        [HttpPost]
        [Route("addBiometricWorker")]
        public IHttpActionResult AddBiometricWorker(Object data, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    dynamic parsedData = JsonConvert.DeserializeObject(data.ToString());

                    // Deserializar los arreglos de 'worker' y 'biometric'
                    var worker = Int32.Parse(parsedData.worker.ToString());
                    var biometric = Int32.Parse(parsedData.biometric.ToString());
                    bool exists = _humanresourceService.
                                    HmnBiometricWorker_CheckBiometricWorkerExists(worker, biometric);
                    if (!exists)
                    {
                        // Si no existe, crear el objeto HmnBiometricWorker
                        HmnBiometricWorker obj = new HmnBiometricWorker();
                        obj.BieID = biometric;
                        obj.WkrID = worker;
                        obj.UsrCreateID = requestID;

                        // Guardar el objeto en la base de datos
                        _humanresourceService.HmnBiometricWorker_S(obj);
                    }

                    //retornar await
                    return Ok("Trabajador " + worker + " agregado al biometrico " + biometric);

                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Listar_Huellas
        [HttpPost]
        [Route("listFingerPrintUser")]
        public IHttpActionResult HmnBiometricWorkerFingerPrint_L(int NtpID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnBiometricWorkerFingerPrint_L(NtpID);
                        return Ok(dta);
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
        #endregion

        [HttpPost]
        [Route("WorkersConvertExcel")]
        public HttpResponseMessage HmnWorkersConvertExcel_ConvertExcel(List<HmnBiometricWorkerExcelCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(obj);
                    //seleccionar el primer objeto de la lista para obtener el nombre del reporte
                    fileName = "Trabajadores en Reloj " + obj[0].BIOMETRICO;
                    filter = "";
                }
                else
                {
                    dt = new DataTable();
                }
                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
    }
}

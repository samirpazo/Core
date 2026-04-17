
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/DocumentSignature")]
    public class DocumentSignatureController : BaseApiController
    {

        ITechnicalAssistanceService _technicalAssistanceService;

        public DocumentSignatureController(ITechnicalAssistanceService technicalAssistanceService)
        {
            _technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasDocumentSignaturePagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasDocumentSignature_P(dtr);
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


        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasDocumentSignature_Save([FromBody] TasDocumentSignature obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    obj = _technicalAssistanceService.TasDocumentSignature_Save(obj);
                    return Ok(obj);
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
        [Route("ListMobile")]
        public IHttpActionResult TasDocumentSignatureListMobile([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        var dta = _technicalAssistanceService.TasDocumentSignatureListMobile(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Sin Datos");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("saveMobile")]
        public IHttpActionResult TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                _technicalAssistanceService.TasDocumentSignature_SaveMobile(obj, this.ParameterDev.RutaAnexosSAP);

                return Ok(new { Success = true, Message = "Permiso guardado correctamente." });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("saveElectronicSignature")]
        public IHttpActionResult TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                _technicalAssistanceService.TasDocumentSignature_SaveElectronicSignature(obj, this.ParameterDev.RutaAnexosSAP);

                return Ok(new { Success = true, Message = "Documento firmado de manera electronica." });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }




    }
}
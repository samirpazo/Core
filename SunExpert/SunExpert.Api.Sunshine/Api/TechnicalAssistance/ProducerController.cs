using System;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.General.Domain;
using SunExpert.General.Service;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    //[Authorize]
    [RoutePrefix("api/producer")]
    public class ProducerController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;
        ISecurityService _securityService;
        IGeneralService _generalService;

        public ProducerController(ITechnicalAssistanceService _technicalAssistanceService, ISecurityService _securityService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
            this._securityService = _securityService;
            _generalService = new GeneralService();
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasProducerPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasProducer_P(dtr);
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
        public IHttpActionResult TasProducer_Save(TasProducer obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasProducer_Save(obj));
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
        [Route("getproducer")]
        public IHttpActionResult TasProducerS(string dni)
        {
            try
            {
                TasProducerCE obj = _technicalAssistanceService.TasProducerS(dni);
                return Ok(obj);
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("loadsap")]
        public IHttpActionResult LoadSAP(TasProducer tasprd, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = requestID });

                        if (userSAP != null)
                        {
                            //aqui va el metodo para cargar a SAP
                            _technicalAssistanceService.ProducerLoadSAP(tasprd, userSAP);
                            return Ok();
                        }
                        else
                        {
                            return BadRequest("Usuario no tiene cuenta de SAP asociada");
                        }
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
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
        [Route("naturalcreate")]
        public IHttpActionResult CreateNaturalPerson([FromBody] GenNaturalPerson prs, int usrID)
        {
            try
            {
                if (prs != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenNaturalPersonInsert(prs, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        [Route("createjuridic")]
        public IHttpActionResult CreateJuridicPerson([FromBody] GenJuridicPerson jrp, int usrID)
        {
            try
            {
                if (jrp != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenJuridicPersonInsert(jrp, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        [Route("GetProducerName")]
        public IHttpActionResult ConsultApi(string document, int TypeSupplier)
        {
            try
            {

                dynamic objJson = JsonConvert.DeserializeObject(_technicalAssistanceService.ConsultApi(document, TypeSupplier));

                TasProducerCE obj = new TasProducerCE();
                obj.PrdCardName = objJson[0]["nombre"].ToString();
                obj.PrdAddress = objJson[0]["direccion"].ToString();

                return Ok(obj);
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("GetProducerBank")]
        public IHttpActionResult TasProducerBank_S(int PrdID)
        {
            try
            {
                return Ok(_technicalAssistanceService.TasProducerBank_S(PrdID));
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("saveBank")]
        public IHttpActionResult TasProducerBank_Save(TasProducerBank obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasProducerBank_Save(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}

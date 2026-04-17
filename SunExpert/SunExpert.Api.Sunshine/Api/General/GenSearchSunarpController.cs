using System;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.General.Domain.Customize;
using SunExpert.General.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/general")]
    public class GenSearchSunarpController : BaseApiController
    {
        #region Parameters
        IGeneralService _generalService;
        #endregion

        #region Constructor
        public GenSearchSunarpController(IGeneralService generalService)
        {
            _generalService = generalService;
        }
        #endregion


        [HttpPost]
        [Route("searchsunarp")]
        public IHttpActionResult ConsultApi(string document, int requestID)
        {
            try
            {
                if (document != null)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        dynamic objJson = JsonConvert.DeserializeObject(_generalService.ConsultApi(document));

                        GenSunarpCE obj = new GenSunarpCE();
                        obj.SunName = objJson[0]["nombre"].ToString();
                        if (document.Length == 8)
                        {
                            obj.SunNames = objJson[0]["nombres"].ToString();
                            obj.SunFatherName = objJson[0]["apellidoPaterno"].ToString();
                            obj.SunMotherName = objJson[0]["apellidoMaterno"].ToString();
                        }
                        obj.SunTypeDocument = objJson[0]["tipoDocumento"].ToString();
                        obj.SunNumberDocument = objJson[0]["numeroDocumento"].ToString();
                        obj.SunState = objJson[0]["estado"].ToString();
                        obj.SunCondition = objJson[0]["condicion"].ToString();
                        obj.SunAddress = objJson[0]["direccion"].ToString();
                        obj.SunUbigeo = objJson[0]["ubigeo"].ToString();
                        obj.SunViaType = objJson[0]["viaTipo"].ToString();
                        obj.SunViaName = objJson[0]["viaNombre"].ToString();
                        obj.SunZonCode = objJson[0]["zonaCodigo"].ToString();
                        obj.SunZonType = objJson[0]["zonaTipo"].ToString();
                        obj.Sunnumber = objJson[0]["numero"].ToString();
                        obj.SunInside = objJson[0]["interior"].ToString();
                        obj.SunLot = objJson[0]["lote"].ToString();
                        obj.SunDpto = objJson[0]["dpto"].ToString();
                        obj.SunApple = objJson[0]["manzana"].ToString();
                        obj.SunKM = objJson[0]["kilometro"].ToString();
                        obj.SunDistrict = objJson[0]["distrito"].ToString();
                        obj.SunProvince = objJson[0]["provincia"].ToString();
                        obj.SunDepartment = objJson[0]["departamento"].ToString();

                        return Ok(obj);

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

                return BadRequest(e.Message);
            }
        }
    }
}
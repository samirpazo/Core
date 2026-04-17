using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    [RoutePrefix("api/Detraction")]
    public class DetractionController : BaseApiController
    {
        private IManagementService _mangementService;
        public DetractionController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Detraction_Save([FromBody] List<MngOperation> obj, int requestID)
        {

            try
            {
                var ruta = "";
                string fileName = "";
                ruta = ParameterDev.RutaAnexosSAP;

                if (obj != null && requestID > 0)
                {
                    List<MngOperation> list = new List<MngOperation>();
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        for (int i = 0; i < obj.Count; i++)
                        {
                            MngOperationCE ob = new MngOperationCE();
                            MngOperation temp = new MngOperation();

                            MngOperationCE dta = _mangementService.MngDetractionCE_Validation(obj[i].DocNum, obj[i].IsOperation);

                            if (dta.TypeError == 0)
                            {
                                temp.OptID = 0;
                                temp.DocNum = obj[i].DocNum;
                                temp.OptParameter = dta.OptParameter;
                                temp.OptFile = ruta + obj[i].OptFile;
                                temp.OptMessage = dta.OptMessage;
                                temp.UsrCreateID = requestID;
                                temp.TypeOperation = obj[i].TypeOperation;
                                _mangementService.MngOperationInsert(temp, requestID);
                            }
                            else
                            {
                                temp.DocNum = obj[i].DocNum;
                                temp.OptMessage = dta.OptMessage;
                                list.Add(temp);
                            }
                        }
                        return Ok(list);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores vacios");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

    }
}

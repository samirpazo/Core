using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Service;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnRecruitmentCall")]
    public class HmnRecruitmentCallController : BaseApiController
    {
        private IHumanResourceService _humanresourceService;

        public HmnRecruitmentCallController(IHumanResourceService _humanresourceService)
        {
            this._humanresourceService = _humanresourceService;
        }

        [HttpPost]
        [Route("listPerson")]
        public IHttpActionResult HmnRecruitmentCall_L(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _humanresourceService.HmnRecruitmentCall_L();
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
    }
}

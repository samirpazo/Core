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
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HmnAgreementMovemt")]
    public class HmnAgreementMovemtController : BaseApiController
    {
        private readonly IHumanResourceService _humanResourceService;

        // Constructor
        public HmnAgreementMovemtController(IHumanResourceService humanResourceService)
        {
            _humanResourceService = humanResourceService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnAgreementMovemt_Save([FromBody] HmnAgreementMovemts mvn, int requestID)
        {
            try
            {
                if (mvn != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        bool response = _humanResourceService.HmnAgreementMovemt_S(mvn, requestID);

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

    }
}
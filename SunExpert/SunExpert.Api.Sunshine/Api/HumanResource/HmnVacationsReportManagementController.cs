using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Mail;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Data;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnVacationsReportManagement")]
    public class HmnVacationsReportManagementController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        private IHttpActionResult status;

        public HmnVacationsReportManagementController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnVacationsReportManagement_P(HmnVacationsReportManagementFilter obj, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_humanresourceService.HmnVacationsReportManagement_P(obj));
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
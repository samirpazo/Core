//using SunExpert.HumanResource;
//using SunExpert.HumanResource.Service;
using System;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HumanResource/OrganizationLevel")]
    [Authorize]
    public class OrganizationLevelController : BaseApiController
    {
        IHumanResourceService _HumanResourceService;

        // GET: Definition
        public OrganizationLevelController(IHumanResourceService humanresourceService) => _HumanResourceService = humanresourceService;
        [HttpPost]
        [Route("list")]
        [AllowAnonymous]
        public IHttpActionResult HmnOrganizationLevel_List(HmnOrganizationLevelCE parent)
        {
            try { return Ok(_HumanResourceService.HmnOrganizationLevelList(parent)); }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("org")]
        [AllowAnonymous]
        public IHttpActionResult PositionsOrganizationGraphic(HmnOrganizationLevelCE parent)
        {
            try { return Ok(_HumanResourceService.PositionsOrganizationGraphic(parent)); }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("NoList")]
        [AllowAnonymous]
        public IHttpActionResult HmnOrganizationLevel_NoList([FromBody] DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter dta = new DataTableAdapter();
                dta = _HumanResourceService.HmnOrganizationNoLevel(dtr);
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("Save")]
        [AllowAnonymous]
        public IHttpActionResult HmnOrganizationLevelSave([FromBody] HmnOrganizationLevel dtr, int UsrID)
        {
            try
            {
                int dta = _HumanResourceService.HmnOrganizationLevelSave(dtr, UsrID);
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }




    }
}
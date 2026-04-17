using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    public class ScireSAPController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        ISecurityService _securityService;
        // GET: JournalEntryToSAP
        public ScireSAPController(IHumanResourceService humanresourceService, ISecurityService securityService)
        {
            _humanresourceService = humanresourceService;
            _securityService = securityService;
        }
        [HttpPost]
        [Route("api/sciresap/pagination")]
        public IHttpActionResult HmnJournalEntryByPagination(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        HmnJournalEntryCE obj = dtr.GetFilter<HmnJournalEntryCE>();
                        DataTableAdapter dta = _humanresourceService.HmnJournalEntryCEByPagination(dtr, obj);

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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/sciresap/loadsap")]
        public IHttpActionResult LoadSAP(int requestID)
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
                            _humanresourceService.HmnJournalEntryLoadSAP(userSAP);
                            return Ok();
                        }
                        else
                            return BadRequest("Usuario no tiene cuenta de SAP asociada");
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/sciresap/loadsap_api")]
        public async Task<IHttpActionResult> LoadSAP_API(int requestID)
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
                            await _humanresourceService.HmnJournalEntryLoadSAP_API(userSAP);
                            return Ok();
                        }
                        else
                            return BadRequest("Usuario no tiene cuenta de SAP asociada");
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/sciresap/save")]
        public IHttpActionResult Save(HmnJournalEntryCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _humanresourceService.HmnJournalEntryCEUpdate(obj);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }
    }
}
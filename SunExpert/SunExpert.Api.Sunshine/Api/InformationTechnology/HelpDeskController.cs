using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Mail;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/helpdesk")]
    public class HelpDeskController : BaseApiController
    {


        [HttpPost]
        [Route("list")]
        public async Task<IHttpActionResult> GetEmailsAsync(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        // _informationTechnologyService.IteEquipmentAssignment_AssignQr(teaID);
                        var mess = await MailHelper.GetEmailsAsync();
                        return Ok(mess);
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
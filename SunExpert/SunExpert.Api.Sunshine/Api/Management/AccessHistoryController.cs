using System;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Management.Domain;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [RoutePrefix("api/accesshistory")]
    public class AccessHistoryController : BaseApiController
    {
        // GET: AccessHistory
        IManagementService _mangementService;
        public AccessHistoryController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }
        [HttpPost]
        [Route("accesscontrolreport")]
        public HttpResponseMessage MealByPersonReport(MngAccessHistoryCE obj)
        {
            DataTable dt = _mangementService.MngAccessHistoryReport(obj);

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dt, "REGISTROS DE ACCESO DE PERSONAL: ", "DESDE " + obj.BeginDate.ToString("dd-MM-yyyy") + "HASTA " + obj.EndDate.ToString("dd-MM-yyyy")).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }
        [HttpPost]
        [Route("controlaccess")]
        //  [Authorize]
        public IHttpActionResult MngAccessHistoryByPerson(string number, int usrID, byte controlaccess, byte registerHistory)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == usrID)
                {
                    MngAccessHistoryCE obj = new MngAccessHistoryCE();
                    obj.PrsDocumentNumber = number;
                    obj.UsrID = usrID;
                    obj.UsrName = base.GetCurrentUser(HttpContext.Current).UsrName;
                    obj.TypeControlAccess = controlaccess;
                    obj.RegisterHistory = registerHistory;
                    MngAccessHistoryCE mah = _mangementService.MngAccessHistoryByPerson(obj);


                    return Ok(mah);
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
        [Route("accesscontrolreport_excel")]
        public IHttpActionResult MealByPersonReport_Excel(MngAccessHistoryCE obj)
        {
            DataTable dt = _mangementService.MngAccessHistoryReport(obj);
            return Ok(dt);
        }

    }
}
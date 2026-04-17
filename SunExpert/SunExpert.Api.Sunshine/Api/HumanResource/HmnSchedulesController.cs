using System;
using System.Web;
using System.Web.Http;
using SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnSchedules")]
    public class HmnSchedulesController : BaseApiController
    {
        private IHumanResourceService _humanresourceService;

        public HmnSchedulesController(IHumanResourceService _humanresourceService)
        {
            this._humanresourceService = _humanresourceService;
        }

        #region HmnSchedules_P
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnSchedules_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _humanresourceService.HmnSchedules_P(obj);
                        return Ok(model);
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
        #endregion

        #region HmnSchedules_S
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnSchedules_S(HmnSchedules obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_humanresourceService.HmnSchedules_S(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        #endregion

        #region HmnSchedules_L
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnSchedules_L()
        {
            try
            {
                var dta = _humanresourceService.HmnSchedules_L();
                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region getDetailsByID
        [HttpPost]
        [Route("getDetailsByID")]
        public IHttpActionResult HmnSchedules_getDetailsByID(int SdsID, int requestID)
        {
            try
            {
                if (SdsID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_humanresourceService.HmnSchedules_getDetailsByID(SdsID));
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
        #endregion

        #region saveDetailsByID
        [HttpPost]
        [Route("saveDetailsByID")]
        public IHttpActionResult HmnSchedules_saveDetailsByID([FromBody] SaveDetailScheduleRequest request , int requestID)
        {
            try
            {
                if (request.SdsID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        for (int i = 0; i < request.Days.Length; i++)
                        {
                            HmnSchedulesDetail obj = new HmnSchedulesDetail();
                            obj.SdsID = request.SdsID;
                            obj.SddType = (byte?)request.SddType;
                            obj.SddDate = (byte?)request.Days[i];
                            obj.SddMin = request.SddMin;
                            obj.SddHourBegin = request.SddHourBegin;
                            obj.SddHourEnd = request.SddHourEnd;
                            obj.UsrCreateID = requestID;
                            _humanresourceService.HmnSchedules_saveDetailsByID(obj);
                        }
                            return Ok(new {success = true});
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region deleteDetailByID
        [HttpPost]
        [Route("deleteDetailByID")]
        public IHttpActionResult HmnSchedules_deleteDetailByID(int SddID, int requestID)
        {
            try
            {
                if (SddID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(new { success = _humanresourceService.HmnSchedules_deleteDetailByID(SddID,requestID) });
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
        #endregion
    }
}

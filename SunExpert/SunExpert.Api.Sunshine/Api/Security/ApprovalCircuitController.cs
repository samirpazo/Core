using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Security
{
    [Authorize]
    public class ApprovalCircuitController : BaseApiController
    {
        private ISecurityService _securityService;
        public ApprovalCircuitController(ISecurityService securityService)
        {
            _securityService = securityService;
        }
        #region ApprobalCircuit
        [HttpPost]
        [Route("api/approvalcircuit/pagination")]
        // GET: api/User
        public IHttpActionResult Pagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalCircuitByPagination(dtr);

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
        [Route("api/approvalcircuit/paginationbyposition")]
        // GET: api/User
        public IHttpActionResult PaginationByPosition([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalCircuitByPosition_P(dtr);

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
        [Route("api/approvalcircuit/save")]
        public IHttpActionResult Create([FromBody] SecApprovalCircuit acc, int requestID)
        {
            try
            {
                if (acc != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecApprovalCircuit response;
                        if (acc.AccID > 0)
                            response = _securityService.SecApprovalCircuitUpdate(acc, requestID);
                        else
                            response = _securityService.SecApprovalCircuitInsert(acc, requestID);

                        return Ok(response);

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
        #endregion

        #region ApprovalLevels
        [HttpPost]
        [Route("api/approvallevels/byDocument")]
        // GET: api/User
        public IHttpActionResult ApprovalLevelsByDocument([FromBody] SecApprovalTransactionCE dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                        return Ok(_securityService.SecApprovalLevelsByDocument(dtr));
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
        [Route("api/approvallevels/pagination")]
        // GET: api/User
        public IHttpActionResult ApprovalLevelsByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalLevelsByPagination(dtr);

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
        [Route("api/approvallevels/save")]
        public IHttpActionResult Create([FromBody] SecApprovalLevels alv, int requestID)
        {
            try
            {
                if (alv != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecApprovalLevels response;
                        if (alv.AlvID > 0)
                            response = _securityService.SecApprovalLevelsUpdate(alv, requestID);
                        else
                            response = _securityService.SecApprovalLevelsInsert(alv, requestID);

                        return Ok(response);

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
        #endregion

        #region ApprovalTerms
        [HttpPost]
        [Route("api/approvalterms/pagination")]
        // GET: api/User
        public IHttpActionResult ApprovalTermsByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalTermsByPagination(dtr);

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
        [Route("api/approvalterms/save")]
        public IHttpActionResult Create([FromBody] SecApprovalTerms atm, int requestID)
        {
            try
            {
                if (atm != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecApprovalTerms response;
                        if (atm.AtmID > 0)
                            response = _securityService.SecApprovalTermsUpdate(atm, requestID);
                        else
                            response = _securityService.SecApprovalTermsInsert(atm, requestID);

                        return Ok(response);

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

        #endregion
        #region ApprovalTrigger
        [HttpPost]
        [Route("api/approvaltrigger/pagination")]
        // GET: api/User
        public IHttpActionResult ApprovalTriggerByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalTriggerByPagination(dtr);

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
        [Route("api/approvaltrigger/save")]
        public IHttpActionResult Create([FromBody] SecApprovalTrigger atg, int requestID)
        {
            try
            {
                if (atg != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecApprovalTrigger response;
                        if (atg.AtgID > 0)
                            response = _securityService.SecApprovalTriggerUpdate(atg, requestID);
                        else
                            response = _securityService.SecApprovalTriggerInsert(atg, requestID);

                        return Ok(response);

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
        #endregion
        #region ApprovalTransaction
        [HttpPost]
        [Route("api/approvaltransaction/pagination")]
        // GET: api/User
        public IHttpActionResult SecApprovalTransactionByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _securityService.SecApprovalTriggerByPagination(dtr);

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
        [Route("api/approvaltransaction/save")]
        public IHttpActionResult Create([FromBody] SecApprovalTransaction ats, int requestID)
        {
            try
            {
                if (ats != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        SecApprovalTransaction response;
                        if (ats.AtsID > 0)
                            response = _securityService.SecApprovalTransactionUpdate(ats, requestID);
                        else
                            response = _securityService.SecApprovalTransactionInsert(ats, requestID);

                        return Ok(response);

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
        #endregion


        #region approvaltransaction
        [HttpPost]
        [Route("api/approvaltransaction/approved")]
        // GET: api/User
        public IHttpActionResult SecApprovalTransactionApproved(SecApprovalTransactionCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _securityService.SecApprovalTransactionApproved(obj);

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
        [HttpPost]
        [Route("api/approvaltransaction/slopes")]
        public IHttpActionResult Slopes(DataTableRequest dr, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    return Ok(_securityService.SecApprovalCircuitCE_S(dr));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }
        }

        [HttpPost]
        [Route("api/approvaltransaction/savemasive")]
        public IHttpActionResult LgsRequirement_Save(List<SecApprovalTransactionCE> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    if (obj != null)
                    {

                        foreach (var dto in obj)
                        {
                            dto.UsrCreateID = requestID;
                            _securityService.SecApprovalTransactionApproved(dto);
                        }
                    }
                    return Ok();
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
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    public class NumerationController : BaseApiController
    {
        // GET: Numeration
        IGeneralService _generalService;
        public NumerationController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        #region Numeration
        [HttpPost]
        [Route("api/numeration/pagination")]
        public IHttpActionResult GenNumerationByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenNumerationByPagination(dtr);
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
        [Route("api/numeration/save")]
        public IHttpActionResult Save([FromBody] GenNumeration num, int requestID)
        {
            try
            {
                if (num != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (num.NumID > 0)
                            num = _generalService.GenNumerationUpdate(num, requestID);
                        else
                            num = _generalService.GenNumerationInsert(num, requestID);

                        return Ok(num);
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
        [Route("api/numeration/tablesnonumeration")]
        public IHttpActionResult GenGenericTypeByTablesNoNumeration(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenGenericTypeByTablesNoNumeration();

                    return Ok(list);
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

        #region Numeration Document
        [HttpPost]
        [Route("api/numerationdocument/pagination")]
        public IHttpActionResult GenNumerationDocumentByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenNumerationDocumentByPagination(dtr);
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
        [HttpPost]
        [Route("api/numerationdocument/save")]
        public IHttpActionResult SaveNumerationDocument([FromBody] GenNumerationDocument nud, int requestID)
        {
            try
            {
                if (nud != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (nud.NudID > 0)
                            nud = _generalService.GenNumerationDocumentUpdate(nud, requestID);
                        else
                            nud = _generalService.GenNumerationDocumentInsert(nud, requestID);

                        return Ok(nud);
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
        [Route("api/numerationdocument/current")]
        public IHttpActionResult GenNumerationDocumentCurrent(GenNumerationDocumentCE obj)
        {
            try
            {

                return Ok(_generalService.GenNumerationDocumentCurrent(obj));

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

    }
}
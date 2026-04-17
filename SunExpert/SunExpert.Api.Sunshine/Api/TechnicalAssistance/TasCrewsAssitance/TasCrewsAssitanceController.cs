using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{

    [Authorize]
    [RoutePrefix("api/CrewsAssistance")]
    public class TasCrewsAssitanceController : BaseApiController
    {

        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public TasCrewsAssitanceController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion









        #region Crews Assistance - Cargar Fundo Asignado a Capataz

        [HttpPost]
        [Route("GetFundoAsignement")]
        public IHttpActionResult TasCrewsAssitanceForemanFundAsignement_S(int NtpID, string search,
                                                            int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (NtpID > 0 && usrCurrent == requestID)
                {
                    List<TasCrewsAssistenceFundAsignementCE> list = _technicalAssistanceService.TasCrewsAssitanceForemanFundAsignement_S(NtpID);
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Crews Assistance - Grabar Asistencia FotoCheck - Manual

        [HttpPost]
        [Route("SaveHarvesterFotoCheck")]
        public IHttpActionResult TasCrewsAssitanceHarvester_SaveFotoCheck(TasCrewsAssistanceHarvester obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    string resul;
                    resul = _technicalAssistanceService.TasCrewsAssitanceHarvester_SaveFotoCheck(obj);
                    status = Ok(resul);
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }


        }
        #endregion

        #region Crews Assistance - Delete Asistencia

        [HttpPost]
        [Route("DeleteHarvester")]
        public IHttpActionResult TasCrewsAssitanceHarvester_Delete(int CahID,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    _technicalAssistanceService.TasCrewsAssitanceHarvester_Delete(CahID);
                    status = Ok();
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        #endregion






























        #region Crews Assistance - Cargar Capataz

        [HttpPost]
        [Route("GetForeman")]
        public IHttpActionResult TasCrewsAssitanceForeman_S(string cSupervisorDNI,
                                                            int requestID)
        {
            try
            {
                if (cSupervisorDNI == null)
                {
                    cSupervisorDNI = "";
                }
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasCrewsAssitanceForemanCE> list = _technicalAssistanceService.TasCrewsAssitanceForeman_S(cSupervisorDNI);
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion



        #region Crews Assistance - Cargar Supervisor

        [HttpPost]
        [Route("GetSupervisor")]
        public IHttpActionResult TasCrewsAssitanceSupervisor_S(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasCrewsAssistanceSupervisorCE> list = _technicalAssistanceService.TasCrewsAssitanceSupervisor_S();
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Crews Assistance -  Listar Cosechadores Para Asistencia
        [HttpPost]
        [Route("PaginationForHarvester")]
        public IHttpActionResult TasCrewsAssistanceHarvesterForLoad_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        //TasCrewsAssistanceFilter obj = dtr.GetFilter<TasCrewsAssistanceFilter>();
                        DataTableAdapter dta = _technicalAssistanceService.TasCrewsAssistanceHarvesterForLoad_P(dtr,
                                                                                                      "");
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Crews Assistance -  Listar Cosechadores Con Asistencia
        [HttpPost]
        [Route("PaginationHarvester")]
        public IHttpActionResult TasCrewsAssitanceHarvester_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        //TasCrewsAssistanceFilter obj = dtr.GetFilter<TasCrewsAssistanceFilter>();
                        DataTableAdapter dta = _technicalAssistanceService.TasCrewsAssitanceHarvester_P(dtr,
                                                                                                      "");
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }

            return status;
        }
        #endregion

        #region Crews Assistance - Grabar Asistencia

        [HttpPost]
        [Route("SaveHarvester")]
        public IHttpActionResult TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<string> HarvestedExistentesList = new List<string>();
                    HarvestedExistentesList = _technicalAssistanceService.TasCrewsAssitanceHarvester_Save(obj);
                    status = Ok(HarvestedExistentesList);
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        #endregion








    }
}
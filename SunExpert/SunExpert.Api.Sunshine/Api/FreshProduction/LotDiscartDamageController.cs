using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/lotdiscartdamage")]
    public class LotDiscartDamageController : BaseApiController
    {

        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshProductionService;
        #endregion

        #region Constructor
        public LotDiscartDamageController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        #endregion

        #region Lot Discart Damage - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfLotDiscardDamage_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfLotDiscardDamage_P(dtr);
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

        #region Lot Discart Damage - Guardar Daños de Lote despues de Calibrado
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfLotDiscartDamage_S([FromBody] PrfLotDiscartDamageHeader ldd, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    //foreach (var item in ldd)
                    //{

                    //}
                    //_freshProductionService.PrfLotDiscartDamage_S(ldd);
                    return Ok(_freshProductionService.PrfLotDiscartDamage_S(ldd));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region Lot Discart Damage - Listar todos los daños
        [HttpPost]
        [Route("getDamageList")]
        public IHttpActionResult PrfLotDiscartDamage_L(byte TypeCultive, int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    List<PrfLotDiscartDamageCE> list = _freshProductionService.PrfLotDiscartDamage_L(TypeCultive, RcfID);

                    return Ok(list);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region Lot Discart Damage - Cargar Cabecera
        [HttpPost]
        [Route("getDamageHeader")]
        public IHttpActionResult PrfLotDiscartDamageHeader_S(int RcfID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {

                    PrfLotDiscartDamageHeaderCE list = _freshProductionService.PrfLotDiscartDamageHeader_S(RcfID);

                    return Ok(list);
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        [HttpPost]
        [Route("transferDamage")]
        public IHttpActionResult PrfLotDiscartDamageTranfer_S([FromBody] PrfReceptionFreshCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfLotDiscartDamageTranfer_S(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #endregion

    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Security.Domain;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/mealconsumption")]
    public class MealConsumptionController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        ISecurityService _securityService;
        public MealConsumptionController()
        {
            _securityService = (ISecurityService)(new SecurityService());
            _dinningHallService = (IDinningHallService)(new DinningHallService());
        }
        [HttpPost]
        [Route("pdfConsumos")]
        public HttpResponseMessage PrintReport(MealConsumptionCE obj)
        {
            MealConsumptionCE mc;
            mc = _dinningHallService.MealConsumption_LiquidationSAP(obj);
            MealConsumptionCE cabDet = new MealConsumptionCE { TypeWorkerText = obj.TypeWorkerText, Period = obj.Period };
            List<MealConsumptionCE> cab = new List<MealConsumptionCE>();
            List<MealConsumptionCE> MealByCenterCost = mc.listForCostCenter;
            if (mc.liquidation != null) cabDet.TypeWorkerText = cabDet.TypeWorkerText + " " + mc.liquidation.LqdID.ToString();
            List<MealConsumptionCE> MealByType = mc.listForMeals;
            cabDet.QuantityBreakfast = 0;
            cabDet.QuantityLunch = 0;
            cabDet.QuantityDinner = 0;
            cabDet.QuantityBreak = 0;
            cabDet.DiscountTotal = 0;
            cabDet.PaymentLocal = 0;
            cabDet.Total = 0;
            cabDet.McsQuantity = 0;
            foreach (var I in MealByCenterCost)
            {
                cabDet.QuantityBreakfast = cabDet.QuantityBreakfast + I.QuantityBreakfast;
                cabDet.QuantityLunch = cabDet.QuantityLunch + I.QuantityLunch;
                cabDet.QuantityDinner = cabDet.QuantityDinner + I.QuantityDinner;
                cabDet.QuantityBreak = cabDet.QuantityBreak + I.QuantityBreak;
                cabDet.McsQuantity = cabDet.McsQuantity + I.McsQuantity;
                cabDet.DiscountTotal = cabDet.DiscountTotal + I.McsDiscount;
                cabDet.PaymentLocal = cabDet.PaymentLocal + I.PaymentLocal;
                cabDet.Total = cabDet.Total + I.Total;
            }
            cab.Add(cabDet);
            ReportDocument report = new ReportDocument();
            report.Load(CrystalDirectoryDev + "rptLiquidationDinningHall.rpt");
            DataSet ds = new DataSet();
            DataTable dtCenterCost = CrystalHelper.ConvertToDev(MealByCenterCost);
            dtCenterCost.TableName = "ByCenterCost";
            ds.Tables.Add(dtCenterCost);

            DataTable dtCab = CrystalHelper.ConvertToDev(cab);
            dtCab.TableName = "McsMealConsumption";
            ds.Tables.Add(dtCab);
            DataTable dtMeal = CrystalHelper.ConvertToDev(MealByType);
            dtMeal.TableName = "ByMeal";
            ds.Tables.Add(dtMeal);
            report.SetDataSource(ds);
            Stream st = CrystalHelper.ReportDocumentToStream(report);

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
            return resp;
        }
        [HttpPost]
        [Route("reservesPerson")]
        //  [Authorize]
        public IHttpActionResult reservesPerson(string dtr)
        {
            try
            {
                MngNaturalPersonCE obj = _dinningHallService.MngReserveGenPerson(dtr);

                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("reservesMinus")]
        //  [Authorize]
        public IHttpActionResult reservesMinus(MealConsumptionCE obj, int usrID)
        {
            try
            {
                obj.UsrUpdateID = usrID;
                _dinningHallService.MngMealConsumptionMinus(obj);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("confirm")]
        //  [Authorize]
        public IHttpActionResult confirm(string document)
        {
            try
            {
                MealConsumptionCE obj = _dinningHallService.MealConsumptionConfirm(document);

                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("platospersona")]
        //  [Authorize]
        public IHttpActionResult MealByPerson(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.MealConsumptionGroupByPerson(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("platospersonaplanilla")]
        //  [Authorize]
        public IHttpActionResult MealByPersonByPayroll(DataTableRequest dt)

        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.MealConsumptionGroupByPersonByPayroll(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("pagination")]
        //  [Authorize]
        public IHttpActionResult MealConsumptionPagination(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.MealConsumptionPagination(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("personasConsumos")]
        //  [Authorize]
        public IHttpActionResult MealsGroupByPerson(MealConsumptionCE mc)
        {
            try
            {
                List<MealConsumptionCE> obj = _dinningHallService.MealConsumptionbByPerson(mc);

                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("save")]
        //  [Authorize]
        public IHttpActionResult save(MealConsumption obj, int usrID)
        {
            try
            {
                int ID = _dinningHallService.DghMealConsumptionSave(obj, usrID);

                return Ok(ID);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("savemassive")]
        //  [Authorize]
        public IHttpActionResult saveMassive(List<MealConsumption> list)
        {
            try
            {
                _dinningHallService.DghMealConsumptionSaveMassive(list);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("platospersonadetail")]
        //  [Authorize]
        public IHttpActionResult MealByPersonDetail(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.MealConsumptionGroupByPersonDetail(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("reaservasdetalladas")]
        //  [Authorize]
        public IHttpActionResult ReservesDetail(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.ResevesDetail(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("setStatusLiquidation")]
        //  [Authorize]
        public IHttpActionResult SetStatusLiquidation(MealConsumptionCE mc)
        {
            try
            {
                _dinningHallService.MealConsumptionSetStatusLiquidacion(mc);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("reaservasdetalladasR")]
        //  [Authorize]
        public HttpResponseMessage ReservesDetailR(DataTableRequest dt)
        {

            MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
            DataTable dta = _dinningHallService.ReservesDetailReport(dt, mc);
            DateTime begin = (DateTime)mc.BeginDate;
            DateTime end = (DateTime)mc.EndDate;
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dta, "REPORTE DE CONSUMOS " + mc.TypeWorkerText, "DESDE " + begin.ToString("dd/MM/yyyy")
                + " HASTA " + end.ToString("dd/MM/yyyy")).FileStream)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }
        #region Report
        [Route("Reporteplatospersona")]
        //  [Authorize]
        public HttpResponseMessage MealByPersonReport(DataTableRequest dt)
        {

            MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
            DataTable obj = _dinningHallService.MealConsumptionGroupByPersonReport(dt, mc);
            DateTime begin = (DateTime)mc.BeginDate;
            DateTime end = (DateTime)mc.EndDate;
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(obj, "REPORTE DE CONSUMOS POR PERSONA ", "DESDE "
                + begin.ToString("dd/MM/yyyy") + " HASTA " + end.ToString("dd/MM/yyyy")).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }

        [Route("Reporteplatospersonadetalle")]
        //  [Authorize]
        public HttpResponseMessage MealByPersonReportDetail(DataTableRequest dt)
        {

            MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
            DataTable obj = _dinningHallService.MealConsumptionGroupByPersonReportDetail(dt, mc);
            DateTime begin = (DateTime)mc.BeginDate;
            DateTime end = (DateTime)mc.EndDate;

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(obj, "REPORTE DE CONSUMOS ", " DESDE "
                + begin.ToString("dd/MM/yyyy") + " HASTA " + end.ToString("dd/MM/yyyy")).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }

        [HttpPost]
        [Route("platoscentrocosto")]
        //  [Authorize]
        public IHttpActionResult MealByCostCenter(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                MealConsumptionCE dta = _dinningHallService.MealConsumptionByCostCenter(dt, mc);

                return Ok(new { data = dta.listForCostCenter, RecordsTotal = dta.listForCostCenter.Count, dataMeals = dta.listForMeals });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("liquidationList")]
        //  [Authorize]
        public IHttpActionResult LiquidationList(DataTableRequest dt)
        {
            try
            {

                DataTableAdapter dta = _dinningHallService.DghLiquidation_L(dt);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("liquidationremove")]
        //  [Authorize]
        public IHttpActionResult LiquidationRemove(LiquidationCE dt)
        {
            try
            {

                _dinningHallService.Liquidation_Remove(dt);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("checkliquidation")]
        //  [Authorize]
        public IHttpActionResult MealConsumptionCheckLiquidation(DataTableRequest dt)
        {
            try
            {
                MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
                DataTableAdapter dta = _dinningHallService.MealConsumption_CheckLiquidation(dt, mc);

                return Ok(dta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("loadSAP")]
        //  [Authorize]
        public IHttpActionResult loadSAP(MealConsumptionCE obj, int UssUserCode, string Period)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserCode });

                _dinningHallService.loadSAP(obj, userSAP,
                    this.ParameterDev.ComedorCardCodeSAP,
                    this.ParameterDev.ComedorCardNameSAP,
                    this.ParameterDev.ComedorContactPersonCodSAP,
                    Period,
                    this.ParameterDev.CTAAlimentacionEmpleados,
                    this.ParameterDev.CTAAlimentacionObreros
                    );

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("loadSAP_API")]
        //  [Authorize]
        public async Task<IHttpActionResult> LoadSAPDEMOAsync(MealConsumptionCE obj, int UssUserCode, string Period)       
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserCode });

                bool result = await _dinningHallService.LoadSAPDEMOAsync(obj, userSAP,
                    this.ParameterDev.ComedorCardCodeSAP,
                    this.ParameterDev.ComedorCardNameSAP,
                    this.ParameterDev.ComedorContactPersonCodSAP,
                    Period,
                    this.ParameterDev.CTAAlimentacionEmpleados,
                    this.ParameterDev.CTAAlimentacionObreros
                    );
                
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [Route("platoscentrocostoreport")]
        //  [Authorize]
        public HttpResponseMessage MealByCostCenterReport(DataTableRequest dt)
        {

            MealConsumptionCE mc = dt.GetFilter<MealConsumptionCE>();
            DataTable obj = _dinningHallService.MealConsumptionByCostCenterReport(dt, mc);
            HttpResponseMessage resp;
            DateTime end, begin;
            if (mc.BeginDate != null)
            {
                end = (DateTime)mc.EndDate; begin = (DateTime)mc.BeginDate;
                resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(obj, "REPORTE DE LIQUIDACIÓN ",
                   "DESDE " + begin.ToString("YYYY-MM-DD") + "HASTA " + end.ToString("YYYY-MM-DD")).FileStream)
                };
            }
            else
            {
                resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(obj, "REPORTE DE LIQUIDACIÓN " + mc.Period,
                    "").FileStream)
                };
            }
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }

    }
}
#endregion
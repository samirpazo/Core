using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Http;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/configurationpricegroup")]
    public class ConfigurationPriceGroupController : BaseApiController
    {

        private ITechnicalAssistanceService _technicalAssistanceService;

        public ConfigurationPriceGroupController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasConfigurationPriceGroup_Save(TasConfigurationPriceGroup obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasConfigurationPriceGroup_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("list")]
        #region Listar agrupaciones de configuraciones de precios por certificacion
        public IHttpActionResult TasConfigurationPriceGroup_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasConfigurationPriceGroup_L());
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion


        [HttpPost]
        [Route("detaillist")]
        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        public IHttpActionResult TasConfigurationPriceGroupDetail_L(int CpgID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasConfigurationPriceGroupDetail_L(CpgID));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion




        [HttpPost]
        [Route("groupconfigsave")]
        public IHttpActionResult groupConfigSave(TasGroupConfigSaveCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasConfigurationPrise> group = new List<TasConfigurationPrise>();

                    var dateOne = ObtenerFecha(DateTime.Now.Year, 1, obj.NumberWeeksYear);
                    /*
                                        var dayWeek =  (int) DateTime.Now.DayOfWeek;
                                        dayWeek--;
                                        var dateOne = DateTime.Now.AddDays(-dayWeek);*/
                    List<DateTime> days = new List<DateTime>();
                    for (int i = 0; i < 7; i++)
                    {
                        days.Add(dateOne.AddDays(i));
                    }
                    foreach (var produ in obj.ItemsProdGroupConfig)
                    {
                        foreach (var item in obj.Days)
                        {
                            var i = int.Parse(item) - 1;
                            group.Add(new TasConfigurationPrise()
                            {
                                PrdID = produ.PrdID,
                                CfpDateBegin = days[i],
                                CfpDateEnd = days[i],
                                CfpAmount = obj.Amount,
                                CfpAmountDiscard = obj.AmountDiscard,
                                TypeCurrency = obj.TypeCurrency,
                                TypePrice = obj.TypePrice,
                                CfpStatus = 1,
                                SecStatus = 1,
                                UsrCreateID = requestID,
                                TypeDestiny = 2,
                                TypeCultive = obj.TypeCultive,
                                CfpAmountBolillo = obj.CfpAmountBolillo,
                                CfpAmountDevolution = obj.CfpAmountDevolution,
                                CtgID = obj.CtgID
                            });
                        }
                    }

                    var anws = _technicalAssistanceService.TasConfigurationPriceRange_Save(group);
                    return Ok(anws);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [NonAction]
        public DateTime ObtenerFecha(int anio, int dia, int semana)
        {
            //Declaramos una fecha para el 1 de enero del año que hemos pasado
            DateTime fecha = new DateTime(Convert.ToInt32(anio), 1, 1);
            //Miramos los días que se le tienen que sumar a la primera fecha para tener el primer día deseado
            //Convertimos el día deseado (que se pasa como int (4 = Jueves)) al tipo Enum DayOfWeek
            int daysOffset = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dia.ToString()) - fecha.DayOfWeek;

            //Añadimos los días a la primera fecha, y así ya tenemos el primer dia deseado
            DateTime primerDia = fecha.AddDays(daysOffset);
            //Obtenemos el calendario de la cultura local
            var cal = CultureInfo.CurrentCulture.Calendar;
            //Obtenemos el numero de la semana del día que tenemos calculado
            int primeraSemana = cal.GetWeekOfYear(primerDia, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);


            var numSemana = semana;
            //Si la primeraSemana <= 1 entonces le restamos 1 a numSemana para obtener la fecha correcta
            if (primeraSemana <= 1)
            {
                numSemana -= 1;
            }
            //Multiplicamos el numero de semanas * 7 que son los días y lo añadimos a la fecha, de ésta forma ya tenemos la fecha entera con el día deseado
            DateTime result = primerDia.AddDays(numSemana * 7);

            return result;
        }
    }
}
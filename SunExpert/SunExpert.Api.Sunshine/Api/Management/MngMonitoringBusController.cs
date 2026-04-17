using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [RoutePrefix("api/monitoringbus")]
    [Authorize]
    public class MngMonitoringBusController : BaseApiController
    {
        private readonly IManagementService _mangementService;

        public MngMonitoringBusController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }


        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult MngMonitoringBus_Save(MngMonitoringBus obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngMonitoringBus_Save(obj);


                    return Ok(data);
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


        #region Search
        [HttpPost]
        [Route("search")]
        public IHttpActionResult MngMonitoringBus_Search(MngMonitoringBusCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngMonitoringBus_Search(obj);


                    return Ok(data);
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

        [HttpPost]
        [Route("list")]
        //  [Authorize]
        public IHttpActionResult MngMonitoringBus_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngMonitoringBus_L();


                    return Ok(data);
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
        [Route("pagination")]
        //  [Authorize]
        public IHttpActionResult MngMonitoringBus_P(DataTableRequest dt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngMonitoringBus_P(dt);


                    return Ok(data);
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
        [Route("bus-stops")]
        public IHttpActionResult MngMonitoringBus_BusStop_P(DataTableRequest dt, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngMonitoringBus_BusStop_P(dt);


                    return Ok(data);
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
        [Route("bus-stops/create")]
        public IHttpActionResult MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngMonitoringBus_BusStops_Create(obj);
                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("bus-stops/update")]
        public IHttpActionResult MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngMonitoringBus_BusStops_Update(obj);
                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("bus-stops/delete")]
        public IHttpActionResult MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngMonitoringBus_BusStops_Delete(obj);
                }
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("bus-routes/list")]
        public IHttpActionResult MngBusRoutes_List(MngBusRoute mngBusRoute, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<MngBusRoute> data = _mangementService.MngBusRoutes_List(mngBusRoute.BscID);
                    return Ok(data);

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
        [Route("bus-routes/create")]
        public IHttpActionResult MngBusRoutes_Create(MngBusRoute obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusRoutes_Create(obj);
                    return Ok(data);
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
        [Route("bus-routes/update")]
        public IHttpActionResult MngBusRoutes_Update(MngBusRoute obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusRoutes_Update(obj);
                    return Ok(data);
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
        [Route("bus-routes/delete")]
        public IHttpActionResult MngBusRoutes_Delete(MngBusRoute obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusRoutes_Delete(obj);
                    return Ok(data);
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
        [Route("bus-routes/stops/list")]
        public IHttpActionResult MngBusRoutes_RouteStopList(MngBusRoute mngBusRoute, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<MngBusRouteStopCE> routeStopList = _mangementService.MngBusRoutes_RouteStopList(mngBusRoute.RotID);
                    return Ok(routeStopList);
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
        [Route("bus-routes/stops/create")]
        public IHttpActionResult MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngBusRoutes_BusRouteStopCreate(obj);
                    return Ok(data);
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
        [Route("bus-routes/stops/update")]
        public IHttpActionResult MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngBusRoutes_BusRouteStopUpdate(obj);
                    return Ok(data);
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
        [Route("bus-routes/stops/delete")]
        public IHttpActionResult MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngBusRoutes_BusRouteStopDelete(obj);
                    return Ok(data);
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
        [Route("bus-routes/stops/reorder")]
        public IHttpActionResult MngBusRoutes_BusRouteStopReorder(MngBusRoute mngBusRoute, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngBusRoutes_BusRouteStopReorder(mngBusRoute);
                    return Ok(data);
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
        [Route("bus-routes/stops/time")]
        public IHttpActionResult MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool data = _mangementService.MngBusRoutes_BusRouteStopTime(obj);
                    return Ok(data);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        #region MngBusDriver
        [HttpPost]
        [Route("bus-driver/list")]
        public IHttpActionResult MngBusDriver_List(MngBusDriver obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusDriver_List(obj.BscID);
                    return Ok(data);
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
        [Route("bus-driver/save")]
        public IHttpActionResult MngBusDriver_Save(MngBusDriver obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusDriver_Save(obj);
                    return Ok(data);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                // Devolver el mensaje exacto de la excepción (ej. "El conductor ya se encuentra asignado...")
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("bus-driver/move")]
        public IHttpActionResult MoveBusDriver(BusDriverMove busDriverMove, int requestID)
        {
            try
            {
                var result = _mangementService.MngBusDriver_Move(busDriverMove);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("bus-driver/delete")]
        public IHttpActionResult MngBusDriver_Delete(MngBusDriver obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var data = _mangementService.MngBusDriver_Delete(obj);
                    return Ok(data);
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
    }
    }
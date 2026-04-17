using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {

        #region Guardar
        MngMonitoringBus MngMonitoringBus_Save(MngMonitoringBus obj);
        #endregion

        #region Buscar por dni del conductor
        MngMonitoringBusCE MngMonitoringBus_Search(MngMonitoringBusCE obj);
        #endregion

        List<MngMonitoringBusCE> MngMonitoringBus_L();

        #region Paginacion
        DataTableAdapter MngMonitoringBus_P(DataTableRequest dt);
        DataTableAdapter MngMonitoringBus_BusStop_P(DataTableRequest dt);
        #endregion

        bool MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj);
        bool MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj);
        bool MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj);

        List<MngBusRoute> MngBusRoutes_List(int BscID);
        int MngBusRoutes_Create(MngBusRoute obj);
        bool MngBusRoutes_Update(MngBusRoute obj);
        bool MngBusRoutes_Delete(MngBusRoute obj);

        List<MngBusRouteStopCE> MngBusRoutes_RouteStopList(int RotID);
        bool MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj);
        bool MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj);
        bool MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj);

        bool MngBusRoutes_BusRouteStopReorder(MngBusRoute obj);
        bool MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj);

        #region MngBusDriver
        List<MngBusDriverCE> MngBusDriver_List(int BscID);
        bool MngBusDriver_Save(MngBusDriver obj);
        bool MngBusDriver_Delete(MngBusDriver obj);
        bool MngBusDriver_Move(BusDriverMove obj);

        #endregion
    }
}

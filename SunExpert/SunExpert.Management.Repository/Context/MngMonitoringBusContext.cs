using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {

        #region Paginación
        public DataTableAdapter MngMonitoringBus_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_p"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngMonitoringBusCE> list = ObjContext.Translate<MngMonitoringBusCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;

        }

        public DataTableAdapter MngMonitoringBus_BusStop_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<MngBusStopsFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_BusStop_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("BscID", filter.BscID)
                    , SqlHelper.SqlParameter("IncludeInactive", filter.IncludeInactive)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MngMonitoringBusStops> list = ObjContext.Translate<MngMonitoringBusStops>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion


        #region Buscar por dni del conductor
        public MngMonitoringBusCE MngMonitoringBus_Search(MngMonitoringBusCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_Search"
                    , SqlHelper.SqlParameter("BscDniDriver", obj.BscDniDriver)
                );

            MngMonitoringBusCE dta = ObjContext.Translate<MngMonitoringBusCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion

        public List<MngMonitoringBusCE> MngMonitoringBus_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngMonitoringBus_L"
            );
            return ObjContext.Translate<MngMonitoringBusCE>(reader).ToList();
        }

        public bool MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_BusStops_Create"
                    , SqlHelper.SqlParameter("StpName", obj.StpName)
                    , SqlHelper.SqlParameter("BscID", obj.BscID)
                    , SqlHelper.SqlParameter("StpLatitude", obj.StpLatitude)
                    , SqlHelper.SqlParameter("StpLongitude", obj.StpLongitude)
                    , SqlHelper.SqlParameter("StpObservation", obj.StpObservation)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)

                );

            return true;
        }
        public bool MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_BusStops_Update"
                    , SqlHelper.SqlParameter("StpID", obj.StpID)
                    , SqlHelper.SqlParameter("StpName", obj.StpName)
                    , SqlHelper.SqlParameter("BscID", obj.BscID)
                    , SqlHelper.SqlParameter("StpLatitude", obj.StpLatitude)
                    , SqlHelper.SqlParameter("StpLongitude", obj.StpLongitude)
                    , SqlHelper.SqlParameter("StpObservation", obj.StpObservation)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );

            return true;
        }
        public bool MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngMonitoringBus_BusStops_Delete"
                    , SqlHelper.SqlParameter("StpID", obj.StpID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );

            return true;
        }

        public List<MngBusRoute> MngBusRoutes_List(int BscID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRoutes_List"
                    , SqlHelper.SqlParameter("BscID", BscID)
                );
            List<MngBusRoute> list = new List<MngBusRoute>();
            if (reader.HasRows)
            {
                list = ObjContext.Translate<MngBusRoute>(reader).ToList();
            }
            else
            {
                list = new List<MngBusRoute>();
            }
            return list;
        }
        public int MngBusRoutes_Create(MngBusRoute obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRoutes_Create"
                    //, SqlHelper.SqlParameter("BsrName", obj.RotID)
                    , SqlHelper.SqlParameter("BscID", obj.BscID)
                    , SqlHelper.SqlParameter("RotAlias", obj.RotAlias)
                    , SqlHelper.SqlParameter("RotStartDate", obj.RotStartDate)
                    , SqlHelper.SqlParameter("RotEndDate", obj.RotEndDate)
                );
            int rt = ObjContext.Translate<decimal>(result).FirstOrDefault() is decimal d
            ? (int)d
            : 0;

            return rt;
        }
        public bool MngBusRoutes_Update(MngBusRoute obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRoutes_Update"
                    , SqlHelper.SqlParameter("RotID", obj.RotID)
                    , SqlHelper.SqlParameter("BscID", obj.BscID)
                    , SqlHelper.SqlParameter("RotAlias", obj.RotAlias)
                    , SqlHelper.SqlParameter("RotStartDate", obj.RotStartDate)
                    , SqlHelper.SqlParameter("RotEndDate", obj.RotEndDate)

                );
            return true;
        }
        public bool MngBusRoutes_Delete(MngBusRoute obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRoutes_Delete"
                    , SqlHelper.SqlParameter("RotID", obj.RotID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return true;
        }

        public List<MngBusRouteStopCE> MngBusRoutes_RouteStopList(int RotID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRouteStops_List"
                    , SqlHelper.SqlParameter("RotID", RotID)
                );
            List<MngBusRouteStopCE> list = new List<MngBusRouteStopCE>();
            if (reader.HasRows)
            {
                list = ObjContext.Translate<MngBusRouteStopCE>(reader).ToList();
            }
            else
            {
                list = new List<MngBusRouteStopCE>();
            }
            return list;
        }
        public bool MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRouteStops_Create"
                    , SqlHelper.SqlParameter("RotID", obj.RotID)
                    , SqlHelper.SqlParameter("StpID", obj.StpID)
                    , SqlHelper.SqlParameter("BrsStopOrder", obj.BrsStopOrder)
                    , SqlHelper.SqlParameter("BrsEstimatedTime", obj.BrsEstimatedTime)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );
            return true;
        }

        public bool MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRouteStops_Update"
                    , SqlHelper.SqlParameter("BrsID", obj.BrsID)
                    , SqlHelper.SqlParameter("RotID", obj.RotID)
                    , SqlHelper.SqlParameter("StpID", obj.StpID)
                    , SqlHelper.SqlParameter("BrsStopOrder", obj.BrsStopOrder)
                    , SqlHelper.SqlParameter("BrsEstimatedTime", obj.BrsEstimatedTime)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return true;
        }
        public bool MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRouteStops_Delete"
                    , SqlHelper.SqlParameter("BrsID", obj.BrsID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return true;
        }
        public bool MngBusRoutes_BusRouteStopReorder(MngBusRoute obj)
        {
            var stopOrderItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MngBusRouteStop>>(obj.ReorderData);

            // Crear la tabla de datos que corresponde al tipo RouteStopOrderType
            var stopOrderTable = new System.Data.DataTable();
            stopOrderTable.Columns.Add("BrsID", typeof(int));
            stopOrderTable.Columns.Add("BrsStopOrder", typeof(int));

            // Llenar la tabla con los datos deserializados
            foreach (var item in stopOrderItems)
            {
                stopOrderTable.Rows.Add(item.BrsID, item.BrsStopOrder);
            }

            // Ejecutar el SP con el parámetro TVP
            var sqlParam = SqlHelper.SqlParameter("Temp", stopOrderTable);
            sqlParam.SqlDbType = System.Data.SqlDbType.Structured;
            sqlParam.TypeName = "dbo.RouteStopOrderType";

            var result = SqlHelper.ExecuteDataReader(
                this,
                "MngBusRouteStops_Reorder",
                SqlHelper.SqlParameter("RotID", obj.RotID),
                sqlParam,
                SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            return true;
        }

        public bool MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusRouteStops_UpdateTime"
                    , SqlHelper.SqlParameter("BrsID", obj.BrsID)
                    , SqlHelper.SqlParameter("BrsEstimatedTime", obj.BrsEstimatedTime)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return true;
        }

        #region MngBusDriver
        public List<MngBusDriverCE> MngBusDriver_List(int BscID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusDriver_List"
                    , SqlHelper.SqlParameter("BscID", BscID)
                );
            List<MngBusDriverCE> list = new List<MngBusDriverCE>();
            if (reader.HasRows)
            {
                list = ObjContext.Translate<MngBusDriverCE>(reader).ToList();
            }
            return list;
        }

        public bool MngBusDriver_Save(MngBusDriver obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusDriver_Save"
                    , SqlHelper.SqlParameter("BdrID", obj.BdrID)
                    , SqlHelper.SqlParameter("BscID", obj.BscID)
                    , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                    , SqlHelper.SqlParameter("BdrLicenseNumber", obj.BdrLicenseNumber)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );
            return true;
        }
        public bool MngBusDriver_Move(BusDriverMove obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusDriver_Move"
                    , SqlHelper.SqlParameter("BdrID", obj.BdrID)
                    , SqlHelper.SqlParameter("BscID_New", obj.TargetBscID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return true;
        }

        public bool MngBusDriver_Delete(MngBusDriver obj)
        {
            var result = SqlHelper.ExecuteDataReader(
                    this
                    , "MngBusDriver_Delete"
                    , SqlHelper.SqlParameter("BdrID", obj.BdrID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrCreateID)
                );
            return true;
        }
        #endregion

    }
}

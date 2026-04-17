using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {

        #region Guardar
        public MngMonitoringBus MngMonitoringBus_Save(MngMonitoringBus obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BscID != 0)
                    {
                        uow.ManagementRepository.Attach<MngMonitoringBus>(obj);
                    }
                    else
                    {
                        uow.ManagementRepository.Add<MngMonitoringBus>(obj);
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Buscar por dni del conductor
        public MngMonitoringBusCE MngMonitoringBus_Search(MngMonitoringBusCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_Search(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public List<MngMonitoringBusCE> MngMonitoringBus_L()
        {
            List<MngMonitoringBusCE> dta = new List<MngMonitoringBusCE>();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngMonitoringBus_L();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        #region Paginacion
        public DataTableAdapter MngMonitoringBus_P(DataTableRequest dt)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTableAdapter MngMonitoringBus_BusStop_P (DataTableRequest dt)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_BusStop_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public bool MngMonitoringBus_BusStops_Create(MngMonitoringBusStops obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_BusStops_Create(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngMonitoringBus_BusStops_Update(MngMonitoringBusStops obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_BusStops_Update(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngMonitoringBus_BusStops_Delete(MngMonitoringBusStops obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngMonitoringBus_BusStops_Delete(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<MngBusRoute> MngBusRoutes_List(int BscID)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_List(BscID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public int MngBusRoutes_Create(MngBusRoute obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_Create(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngBusRoutes_Update(MngBusRoute obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_Update(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngBusRoutes_Delete(MngBusRoute obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_Delete(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<MngBusRouteStopCE> MngBusRoutes_RouteStopList(int RotID)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_RouteStopList(RotID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusRoutes_BusRouteStopCreate(MngBusRouteStop obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_BusRouteStopCreate(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngBusRoutes_BusRouteStopUpdate(MngBusRouteStop obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_BusRouteStopUpdate(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool MngBusRoutes_BusRouteStopDelete(MngBusRouteStop obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_BusRouteStopDelete(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusRoutes_BusRouteStopReorder(MngBusRoute obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_BusRouteStopReorder(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusRoutes_BusRouteStopTime(MngBusRouteStop obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusRoutes_BusRouteStopTime(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region MngBusDriver
        public List<MngBusDriverCE> MngBusDriver_List(int BscID)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusDriver_List(BscID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusDriver_Save(MngBusDriver obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusDriver_Save(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusDriver_Move(BusDriverMove obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusDriver_Move(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public bool MngBusDriver_Delete(MngBusDriver obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngBusDriver_Delete(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        }
}

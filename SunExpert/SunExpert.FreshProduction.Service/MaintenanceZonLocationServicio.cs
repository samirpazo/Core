using Sunexpert.FreshProduction.Domain.Entity.Maintenance;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter MaintenanceZonLocation_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.MaintenanceZonLocation_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public MaintenanceZonLocation MaintenanceZonLocation_Save(MaintenanceZonLocation obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ZliID != 0)
                    {
                        uow.FreshProductionRepository.Attach<MaintenanceZonLocation>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<MaintenanceZonLocation>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}

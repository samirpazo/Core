using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public DataTableAdapter PrfMaintenanceGeneral_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfMaintenanceGeneral_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public PrfMaintenanceGeneral PrfMaintenanceGeneral_Save(PrfMaintenanceGeneral obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PrmID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfMaintenanceGeneral>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfMaintenanceGeneral>(obj);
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

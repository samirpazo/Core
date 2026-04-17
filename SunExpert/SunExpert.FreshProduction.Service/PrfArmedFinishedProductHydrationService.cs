using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region Paginacion
        public DataTableAdapter PrfArmedFinishedProductHydration_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfArmedFinishedProductHydration_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Guardar
        public PrfArmedFinishedProductHydration PrfArmedFinishedProductHydration_Save(PrfArmedFinishedProductHydration obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FphID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfArmedFinishedProductHydration>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfArmedFinishedProductHydration>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion

    }
}

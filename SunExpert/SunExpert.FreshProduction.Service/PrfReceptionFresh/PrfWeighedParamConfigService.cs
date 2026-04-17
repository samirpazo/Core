using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region PrfWeighedParamConfig - Paginated 

        public DataTableAdapter PrfWeighedParamConfig_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfWeighedParamConfig_P(dr);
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

        #region PrfWeighedParamConfig - Save
        public PrfWeighedParamConfig PrfWeighedParamConfig_I(PrfWeighedParamConfig obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.WpcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfWeighedParamConfig>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfWeighedParamConfig>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion
    }
}

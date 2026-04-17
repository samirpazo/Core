using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzSelectionGreen_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzSelectionGreen_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public FrzSelectionGreen FrzSelectionGreen_Save(FrzSelectionGreen obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FsgID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzSelectionGreen>(obj);

                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzSelectionGreen>(obj);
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

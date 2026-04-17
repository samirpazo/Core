using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        public FrzCategoryStateFruit FrzCategoryStateFruit_Save(FrzCategoryStateFruit obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CsfID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCategoryStateFruit>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCategoryStateFruit>(obj);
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


        public DataTableAdapter FrzCategoryStateFruit_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCategoryStateFruit_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return list;
            }
        }

    }
}

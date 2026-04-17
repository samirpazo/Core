using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzAssemblyBigBox_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzAssemblyBigBox_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzAssemblyBigBox FrzAssemblyBigBox_Save(FrzAssemblyBigBox fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.AbbID != 0)
                    {
                        if (fas.FrzAssemblyBigBoxDetails != null)
                        {
                            uow.FrozenProductionRepository.Attach<FrzAssemblyBigBoxDetail>(fas.FrzAssemblyBigBoxDetails);
                        }
                        uow.FrozenProductionRepository.Attach<FrzAssemblyBigBox>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzAssemblyBigBox>(fas);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return fas;
            }
        }

        public FrzAssemblyBigBoxCE getFrzAssemblyBigBox(FrzAssemblyBigBox fas)
        {
            FrzAssemblyBigBoxCE frz = new FrzAssemblyBigBoxCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    frz = uow.FrozenProductionRepository.getFrzAssemblyBigBox(fas);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return frz;
        }
    }
}

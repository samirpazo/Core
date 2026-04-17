using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzAssemblyStatic_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzAssemblyStatic_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public FrzAssemblyStatic FrzAssemblyStatic_Save(FrzAssemblyStatic fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (fas.FasID != 0)
                    {
                        if (fas.DataWeightBags != null)
                        {
                            uow.FrozenProductionRepository.Attach<FrzWeightBagStatic>(fas.DataWeightBags);
                        }
                        uow.FrozenProductionRepository.Attach<FrzAssemblyStatic>(fas);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzAssemblyStatic>(fas);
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

        public FrzAssemblyStatic getFrzAssemblyStatic(FrzAssemblyStatic fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    fas = uow.FrozenProductionRepository.getFrzAssemblyStatic(fas);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return fas;
        }

        public List<FrzAssemblyStaticQrCE> FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnAssemblyStatic_GetQr(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public FrzAssemblyStaticCE getCorrelative(FrzAssemblyStatic fas)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.getCorrelative(fas);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
    }
}

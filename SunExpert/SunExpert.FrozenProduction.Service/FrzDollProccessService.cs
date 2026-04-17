
using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    //internal class FrzDollProccessService
    public partial class FrozenProductionService
    {
        public List<FrzLotProductionSelectionPalletCE> FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter)
        {
            List<FrzLotProductionSelectionPalletCE> list = null;
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDollProccess_palletGoing(filter);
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

        public FrzDollProccess FrzDollProccess_Save(FrzDollProccess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DlpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add(obj);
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

        public List<FrzDollProccessCE> FrzDollProccess_L(FrzDollProccessFilterPalletCE obj)
        {
            List<FrzDollProccessCE> list = null;
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDollProccess_L(obj);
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

        public List<FrzDollProccessCE> FrzDollProccess_Storage_L(FrzDollProccessCE fil)
        {
            List<FrzDollProccessCE> list = null;
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDollProccess_Storage_L(fil);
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


        public List<FrzDollProccessCE> FrzCtnDollTable_Filter(FrzDollProccessCE fil)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnDollTable_Filter(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzDollProccessCE savePosition(FrzDollProccessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.savePosition(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzDollProccessCE getDlpCodBase(FrzDollProccessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.getDlpCodBase(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public FrzDollProccessCE FrzDollProccess_saveDiscard(FrzDollProccessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDollProccess_saveDiscard(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
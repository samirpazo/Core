using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzCtnDetailLinesProcess FrzCtnDetailLinesProcess_Save(FrzCtnDetailLinesProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DlpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnDetailLinesProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnDetailLinesProcess>(obj);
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


        public FrzCtnDetailLinesProcessCE FrzCtnTablesByGroup(FrzCtnDetailLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnTablesByGroup(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public int FrzCtnTransferGroup_Upd(FrzCtnDetailLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    //uow.FrozenProductionRepository.FrzCtnTransferGroup_Upd(obj.PdgID.Value, obj.UsrCreateID, obj.UsrUpdateID.Value);
                    return uow.FrozenProductionRepository.FrzCtnTransferGroup_Upd(obj);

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

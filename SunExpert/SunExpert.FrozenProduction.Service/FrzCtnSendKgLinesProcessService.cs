using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        //public FrzCtnSendKgLinesProcess FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcess obj)
        //{
        //    using (IFrozenProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            if (obj.LpcID != 0)
        //            {
        //                uow.FrozenProductionRepository.Attach<FrzCtnSendKgLinesProcess>(obj);
        //            }
        //            else
        //            {
        //                uow.FrozenProductionRepository.Add<FrzCtnSendKgLinesProcess>(obj);
        //            }
        //            uow.SaveChangesTransaction();
        //        }
        //        catch (Exception ex)
        //        {
        //            Logger.LogHelper.Log(Logger.LogTarget.File, ex);
        //            throw ex.GetBaseException();
        //        }
        //        return obj;
        //    }
        //}

        public int FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnSendKgLinesProcess_Save(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public int FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnSendKgLinesProcess_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzCtnSendKgLinesProcessCE> FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnSendKgLinesProcess_List(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public List<FrzCtnLinesProcessConfigHourCondRoleCE> FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessConfigHourCondRole_List(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public void FrzCtnLinesProcessConfigHourCondRole_Save(FrzCtnLinesProcessConfigHourCondRole obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PhrID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnLinesProcessConfigHourCondRole>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnLinesProcessConfigHourCondRole>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}

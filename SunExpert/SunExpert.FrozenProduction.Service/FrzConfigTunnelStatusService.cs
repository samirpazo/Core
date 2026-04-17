using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzConfigTunnelStatus_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzConfigTunnelStatus_P(dr);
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

        public FrzConfigTunnelStatus FrzConfigTunnelStatus_Save(FrzConfigTunnelStatus obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CtsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzConfigTunnelStatus>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzConfigTunnelStatus>(obj);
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


        //public List<FrzConfigTunnelStatusCE> FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj)
        //{
        //    using (IFrozenProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            return uow.FrozenProductionRepository.FrzConfigTunnelStatus_L(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            Logger.LogHelper.Log(Logger.LogTarget.File, ex);
        //            throw ex.GetBaseException();
        //        }
        //    }
        //}
    }
}

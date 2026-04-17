using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    //internal class FrzchamberdispatchtunnelsLevelService
    public partial class FrozenProductionService
    {
        public FrzchamberdispatchtunnelsLevel FrzchamberdispatchtunnelsLevel_Save(FrzchamberdispatchtunnelsLevel obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CdlID != 0)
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
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }


        public DataTableAdapter FrzchamberdispatchtunnelsLevel_P(DataTableRequest obj)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzchamberdispatchtunnelsLevel_P(obj);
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

    }
}

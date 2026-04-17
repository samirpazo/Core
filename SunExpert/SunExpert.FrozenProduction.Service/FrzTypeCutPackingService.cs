using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzTypeCutPacking FrzTypeCutPacking_Save(FrzTypeCutPacking obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TcpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzTypeCutPacking>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzTypeCutPacking>(obj);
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

        public DataTableAdapter FrzTypeCutPacking_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTypeCutPacking_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzTypeCutPackingCE> FrzTypeCutPacking_L(FrzTypeCutPacking dr)
        {
            List<FrzTypeCutPackingCE> list = new List<FrzTypeCutPackingCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTypeCutPacking_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}

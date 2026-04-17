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
        public DataTableAdapter FrzLinesPackingOut_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLinesPackingOut_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public FrzLinesPackingOut FrzLinesPackingOut_Save(FrzLinesPackingOut obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PloID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzLinesPackingOut>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzLinesPackingOut>(obj);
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

        public List<FrzLinesPackingOutCE> FrzLinesPackingOut_L(FrzLinesPackingOut fas)
        {
            List<FrzLinesPackingOutCE> list = new List<FrzLinesPackingOutCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLinesPackingOut_L(fas);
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

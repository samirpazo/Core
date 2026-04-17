using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        public DataTableAdapter FrzLotProductionSelectionPalletDefect_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLotProductionSelectionPalletDefect_P(dr);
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


        public FrzLotProductionSelectionPalletDefect FrzLotProductionSelectionPalletDefect_Save(FrzLotProductionSelectionPalletDefect obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LpdID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzLotProductionSelectionPalletDefect>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzLotProductionSelectionPalletDefect>(obj);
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


        public List<FrzLotProductionSelectionPalletDefectCE> FrzLotProductionSelectionPalletDefect_L(FrzLotProductionSelectionPalletDefectCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletDefect_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

    }
}

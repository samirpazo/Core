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
        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(FrzLotProductionSelectionPalletFilterCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPalletDed_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPallet_S(FrzLotProductionSelectionPalletCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotProductionSelectionPallet_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public FrzLotProductionSelectionPallet FrzLotProductionSelectionPallet_Save(FrzLotProductionSelectionPallet obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LpsID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzLotProductionSelectionPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzLotProductionSelectionPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }

        }


    }
}

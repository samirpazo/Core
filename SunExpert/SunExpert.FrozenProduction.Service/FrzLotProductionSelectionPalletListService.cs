using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public int FrzLotProductionSelectionPalletList_Save(List<FrzLotProductionSelectionPallet> list)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in list)
                    {
                        this.FrzLotProductionSelectionPallet_Save(item);
                    }
                    return 0;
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

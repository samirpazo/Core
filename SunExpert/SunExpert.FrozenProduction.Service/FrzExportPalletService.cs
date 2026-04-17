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

        public DataTableAdapter FrzExportPallet_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzExportPallet_P(dr);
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


        public FrzExportPallet FrzExportPallet_Save(FrzExportPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ExpID != 0)
                    {
                        List<FrzExportPalletDetail> details = obj.FrzExportPalletDetails;
                        obj.FrzExportPalletDetails = null;
                        uow.FrozenProductionRepository.Attach(obj);

                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].ExpID = obj.ExpID;
                                uow.FrozenProductionRepository.Attach(details[i]);
                            }
                        }
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzExportPallet>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }


        public List<FrzProcessPalletCE> FrzProcessPallet_L()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzProcessPallet_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public List<FrzExportPalletCE> FrzExportPalletKG_L(FrzExportPalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzExportPalletKG_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<FrzExportPalletAvailableKGCE> FrzExportPalletAvailableKG_L(FrzExportPalletFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzExportPalletAvailableKG_L(obj);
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

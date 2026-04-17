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

        public DataTableAdapter FrzDisinfectedPallet_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDisinfectedPallet_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public List<FrzDisinfectedPalletCE> FrzDisinfectedPalletSelection_P()
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDisinfectedPalletSelection_P();
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<FrzDisinfectedPalletCE> FrzDisinfectedPallet_List()
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDisinfectedPallet_List();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzDisinfectedPallet FrzDisinfectedPallet_Save(FrzDisinfectedPallet obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DspID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDisinfectedPallet>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDisinfectedPallet>(obj);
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


        public FrzDisinfectedPallet FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DspID == 0)
                    {
                        return uow.FrozenProductionRepository.FrzDisinfectedPalletSelection_I(obj);
                    }
                    else
                    {
                        return uow.FrozenProductionRepository.FrzDisinfectedPalletSelection_U(obj);
                    }

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region Obtener datos para ReportePdf
        public FrzDisinfectedPalletSelectionHeadReportCE FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDisinfectedPalletSelection_ReportPdf(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

        }
        #endregion


    }
}

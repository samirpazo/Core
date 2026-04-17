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
        #region Paginación
        public DataTableAdapter FrzDisinfectedSelection_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDisinfectedSelection_P(dt);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar FrzDisinfectedSelecion
        public FrzDisinfectedSelection FrzDisinfectedSelection_Save(FrzDisinfectedSelection obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DssID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDisinfectedSelection>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDisinfectedSelection>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return obj;
            }
        }
        #endregion


        #region Listar lotes recepcionados y calibrados
        public List<FrzLotReceptionCalibratedCE> FrzLotReceptionCalibrated_L()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzLotReceptionCalibrated_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Paginar todas las parihuelas que estan siendo calibradas ahora
        public DataTableAdapter FrzLotProdCalibratedSupply_PagToday(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzLotProdCalibratedSupply_PagToday(dt);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region List
        public List<FrzDisinfectedSelectionCE> FrzDisinfectedSelection_L(FrzDisinfectedSelectionCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDisinfectedSelection_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Obtener datos para ReportePdf
        public FrzDisinfectedSelectionHeadReportCE FrzDisinfectedSelection_ReportPdf(FrzDisinfectedSelectionCE dr)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDisinfectedSelection_ReportPdf(dr);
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

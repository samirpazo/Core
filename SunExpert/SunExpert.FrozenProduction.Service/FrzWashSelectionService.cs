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
        public DataTableAdapter FrzWashSelection_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzWashSelection_P(dt);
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


        #region Listar todos los lotes que estan siendo calibrados
        public List<FrzReceptionFrozenSapCE> FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzWashSelection_LotCalibratedToday(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Guardar FrzWashSelecion
        public FrzWashSelection FrzWashSelection_Save(FrzWashSelection obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WssID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzWashSelection>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzWashSelection>(obj);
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


        #region Obtener datos para ReportePdf
        public FrzWashSelectionHeadReportCE FrzWashSelection_ReportPdf(FrzWashSelectionCE dr)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzWashSelection_ReportPdf(dr);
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

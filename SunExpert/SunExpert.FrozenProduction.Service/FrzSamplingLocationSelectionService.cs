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

        #region Paginado
        public DataTableAdapter FrzSamplingLocationSelection_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzSamplingLocationSelection_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion


        #region Listar los lugares de muestra selección
        public List<FrzSamplingLocationSelectionCE> FrzSamplingLocationSelection_L(FrzSamplingLocationSelectionCE obj)
        {
            List<FrzSamplingLocationSelectionCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzSamplingLocationSelection_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }
        #endregion


        #region Guardar 
        public FrzSamplingLocationSelection FrzSamplingLocationSelection_Save(FrzSamplingLocationSelection obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SlsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzSamplingLocationSelection>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzSamplingLocationSelection>(obj);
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
        #endregion



    }
}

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
        #region Guardar
        public FrzPackingLinesProcessPause FrzPackingLinesProcessPause_Save(FrzPackingLinesProcessPause obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LpsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzPackingLinesProcessPause>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingLinesProcessPause>(obj);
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


        #region Listar el ulitmo estado de la linea
        public List<FrzPackingLinesProcessPauseCE> FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLinesProcessPause_LastPauseByLine(obj);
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

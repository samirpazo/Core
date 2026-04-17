using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        #region Guardar
        public FrzCtnLinesProcessStop FrzCtnLinesProcessStop_Save(FrzCtnLinesProcessStop obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LpsID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnLinesProcessStop>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnLinesProcessStop>(obj);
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
        public FrzCtnLinesProcessStopCE FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessStop_LastStopByLine(obj);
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

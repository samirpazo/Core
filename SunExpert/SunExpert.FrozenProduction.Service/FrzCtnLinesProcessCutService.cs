using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        #region Guardar corte
        public int FrzCtnLinesProcessCut_Save(List<FrzCtnLinesProcessCutCE> obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (FrzCtnLinesProcessCutCE item in obj)
                    {
                        uow.FrozenProductionRepository.FrzCtnLinesProcessCut_Save(item);
                        uow.SaveChangesTransaction();
                    }
                    //uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return 0; // verificar
            }
        }

        public List<FrzCtnLinesProcessCutCE> FrzCtnOutputWeihgtConditioned(FrzCtnLinesProcessCutCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnOutputWeihgtConditioned(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
    }
}

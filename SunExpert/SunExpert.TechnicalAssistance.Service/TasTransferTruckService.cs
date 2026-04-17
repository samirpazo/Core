using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region Paginado de transbordos
        public DataTableAdapter TasTransferTruck_P(DataTableRequest dt)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    da = uow.TechnicalAssistanceRepository.TasTransferTruck_P(dt);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region Guardar de transbordos
        public TasTransferTruck TasTransferTruck_Save(TasTransferTruck obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.TftID != 0)
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasTransferTruck>(obj);
                        ouw.SaveChangesTransaction();
                    }
                    else
                        ouw.TechnicalAssistanceRepository.Add<TasTransferTruck>(obj);
                    ouw.SaveChangesTransaction();

                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
            return obj;
        }
        #endregion
    }
}

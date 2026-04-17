using System;
using System.Data;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTable FrzReportKardexMaduration(FrzReportKardexMadurationCE obj)
        {
            try
            {
                using (IFrozenProductionUoW uow = GetUoWInstance())
                {
                    return uow.FrozenProductionRepository.FrzReportKardexMaduration(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw;
            }
        }
    }
}

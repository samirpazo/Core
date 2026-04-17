using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfCreateLayetteCE> SelectPallet()
        {
            try
            {
                List<PrfCreateLayetteCE> dta = new List<PrfCreateLayetteCE>();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    dta = uow.FreshProductionRepository.SelectPallet();
                    return dta;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
    }
}

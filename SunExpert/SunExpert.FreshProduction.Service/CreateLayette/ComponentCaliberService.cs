using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfCreateLayetteCE> listCaliber()
        {
            try
            {
                List<PrfCreateLayetteCE> dta = new List<PrfCreateLayetteCE>();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    dta = uow.FreshProductionRepository.listCaliber();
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

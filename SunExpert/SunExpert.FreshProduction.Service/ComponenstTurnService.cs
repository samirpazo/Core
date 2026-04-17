using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;


namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfTurnCE> ListTurn()
        {
            try
            {
                List<PrfTurnCE> list = new List<PrfTurnCE>();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    list = uow.FreshProductionRepository.ListTurn();
                    return list;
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

using System;
using System.Collections.Generic;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public List<LgsPaymentTermsCE> LgsPaymentTerms_L(string search)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsPaymentTerms_L(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService

    {
        public List<LgsOrderTraceability> LgsOrderTraceability_List(string ArtCode)
        {
            List<LgsOrderTraceability> dta = new List<LgsOrderTraceability>();

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.LogisticsRepository.LgsOrderTraceability_List(ArtCode);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
    }
}

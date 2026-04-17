using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Crm.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Crm.Service
{
    public partial class CrmService
    {
        public List<CrmHomeGetStatsCE> CrmHome_getStats(CrmHomeFilter obj)
        {
            using (ICrmUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.CrmRepository.CrmHome_getStats(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}

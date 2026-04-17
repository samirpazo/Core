using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Crm.RepositoryInterface.Repository
{
    public partial interface ICrmRepository
    {
        List<CrmHomeGetStatsCE> CrmHome_getStats(CrmHomeFilter obj);
    }
}

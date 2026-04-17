using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Crm.ServiceInterface
{
    public partial interface ICrmService
    {
        List<CrmHomeGetStatsCE> CrmHome_getStats(CrmHomeFilter obj);
    }
}

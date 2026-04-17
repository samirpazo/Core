using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Crm.Repository
{
    public partial class CrmRepository
    {
        public List<CrmHomeGetStatsCE> CrmHome_getStats(CrmHomeFilter obj)
        {
            return _DbContext.CrmHome_getStats(obj);
        }
    }
}

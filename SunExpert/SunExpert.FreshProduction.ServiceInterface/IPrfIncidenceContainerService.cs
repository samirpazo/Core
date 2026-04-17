using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfIncidenceContainer PrfIncidenceContainer_Save(PrfIncidenceContainer obj);
        DataTableAdapter PrfIncidenceContainer_P(DataTableRequest dr);
        List<PrfContainer> Container_List();

    }
}
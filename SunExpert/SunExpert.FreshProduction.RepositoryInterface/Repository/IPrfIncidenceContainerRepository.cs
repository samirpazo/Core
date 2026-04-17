using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrfIncidenceContainer_P(DataTableRequest dr);
        List<PrfContainer> Container_List();

    }
}

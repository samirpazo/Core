using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr);
        List<PrfLayetteIncidenceCE> Layette_List();
        List<PrfLotProductionFilterCE> LotProduction_List(int status, int LayID);
    }
}

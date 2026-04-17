using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository : IRepositoryDev
    {
        DataTableAdapter PrLotProductionDiscart_P(DataTableRequest dr);
        List<PrfDetailaDiscartLprCE> LotDetailDiscartLpr_List(int lote);
        List<PrfLotProduction_LotDiscartCE> PrfLotProduction_LotDiscart_List(int lotediscart);
    }
}
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrLotProductionDiscart_P(DataTableRequest obj)
        {
            return _DbContext.PrLotProductionDiscartByPagination(obj);
        }
        public List<PrfDetailaDiscartLprCE> LotDetailDiscartLpr_List(int lote)
        {
            return _DbContext.LotDetailDiscartLpr_List(lote);
        }
        public List<PrfLotProduction_LotDiscartCE> PrfLotProduction_LotDiscart_List(int lotediscart)
        {
            return _DbContext.PrfLotProduction_LotDiscart_List(lotediscart);
        }
    }
}


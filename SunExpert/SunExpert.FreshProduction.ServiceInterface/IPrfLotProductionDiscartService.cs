using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrLotProductionDiscart_P(DataTableRequest dr);
        void PrfLotProductionDiscart_Save(PrfLotProductionDiscart obj);
        List<PrfDetailaDiscartLprCE> LotDetailDiscartLpr_List(int Lotediscart);
        List<PrfLotProduction_LotDiscartCE> PrfLotProduction_LotDiscart_List(int Lotediscart);

    }
}


using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        PrfIncidence PrfLayetteIncidence_Save(PrfIncidence obj);
        DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr);
        List<PrfLayetteIncidenceCE> Layette_List();
        List<PrfLotProductionFilterCE> LotProduction_List(int status, int LayID);
    }
}

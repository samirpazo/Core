using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfChamberWarehouse_P(DataTableRequest dtr);
        List<PrfChamberWarehouseCE> PrfChamberWarehouse_ByPltCorrelative(int PltCorrelative, int TypeDestiny);
        PrfCoolingChamber PrfChamberWarehouse_S(PrfCoolingChamber obj);
    }
}

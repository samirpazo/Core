using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region - reporte de entradas y salidos de material prima en frescos
        List<PrfEntryMaterialRawCE> PrfEntryMaterialRaw_R(PrfEntryMaterialRawFilter obj);

        #endregion

    }
}

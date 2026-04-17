using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region - reporte de entradas y salidos de material prima en frescos
        List<PrfEntryMaterialRawCE> PrfEntryMaterialRaw_R(PrfEntryMaterialRawFilter obj);
        #endregion

    }
}

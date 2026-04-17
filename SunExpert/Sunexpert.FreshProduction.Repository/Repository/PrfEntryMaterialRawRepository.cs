using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region - reporte de entradas y salidos de material prima en frescos
        public List<PrfEntryMaterialRawCE> PrfEntryMaterialRaw_R(PrfEntryMaterialRawFilter obj)
        {
            return _DbContext.PrfEntryMaterialRaw_R(obj);
        }
        #endregion

    }
}

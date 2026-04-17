using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        #region Listar todos las jabas dañadas
        public List<FrzDamageJabaCE> FrzDamageJaba_L(FrzDamageJabaCE obj)
        {
            return _DbContext.FrzDamageJaba_L(obj);
        }
        #endregion


        #region Listar todos los lotes recepcionados filtrado por fechas
        public List<FrzReceptionFrozenSapCE> FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj)
        {
            return _DbContext.FrzDamageJaba_ListReceptionFrozen(obj);
        }
        #endregion
    }
}

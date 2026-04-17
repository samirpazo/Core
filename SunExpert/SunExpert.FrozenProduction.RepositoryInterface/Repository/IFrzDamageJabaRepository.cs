using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        #region Listar las jabas dañadas
        List<FrzDamageJabaCE> FrzDamageJaba_L(FrzDamageJabaCE obj);
        #endregion


        #region Listar todos los lotes recepcionados filtrado por fechas
        List<FrzReceptionFrozenSapCE> FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj);
        #endregion
    }
}

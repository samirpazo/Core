using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Listar todas las jabas dañadas
        List<FrzDamageJabaCE> FrzDamageJaba_L(FrzDamageJabaCE obj);
        #endregion


        #region Listar todos los lotes recepcionados filtrado por fechas
        List<FrzReceptionFrozenSapCE> FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj);
        #endregion

        FrzDamageJaba FrzDamageJaba_Save(FrzDamageJaba obj);


    }
}

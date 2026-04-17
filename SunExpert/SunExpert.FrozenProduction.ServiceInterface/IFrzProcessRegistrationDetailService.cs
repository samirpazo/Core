using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzProcessRegistrationDetail FrzProcessRegistrationDetail_Save(FrzProcessRegistrationDetail obj);

        DataTableAdapter FrzProcessRegistrationDetail_P(DataTableRequest dr);

        #region Obtener todos los detalles de un pallet abastecido
        List<FrzProcessRegistrationDetailCE> FrzProcessRegistrationDetail_Search(FrzProcessRegistrationDetailCE obj);
        #endregion

    }
}

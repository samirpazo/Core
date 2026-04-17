using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzProcessRegistration FrzProcessRegistration_Save(FrzProcessRegistration obj);

        DataTableAdapter FrzProcessRegistration_P(DataTableRequest dr);

        FrzProcessRegistrationCE FrzProcessRegistration_S(FrzProcessRegistrationCE obj);

        #region Obtener todos los saldos que son para verde proceso
        List<FrzDiscardReceptionProcessCE> FrzDiscardReceptionProcess_Search(FrzDiscardReceptionProcessCE obj);
        #endregion

    }
}

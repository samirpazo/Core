using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzProcessRegistration_P(DataTableRequest obj);

        FrzProcessRegistrationCE FrzProcessRegistration_S(FrzProcessRegistrationCE obj);

        #region Obtener todos los saldos que son para verde proceso
        List<FrzDiscardReceptionProcessCE> FrzDiscardReceptionProcess_Search(FrzDiscardReceptionProcessCE obj);
        #endregion

    }
}

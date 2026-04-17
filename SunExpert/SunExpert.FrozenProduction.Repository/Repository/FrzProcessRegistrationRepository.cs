using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzProcessRegistration_P(DataTableRequest obj)
        {
            return _DbContext.FrzProcessRegistration_P(obj);
        }

        public FrzProcessRegistrationCE FrzProcessRegistration_S(FrzProcessRegistrationCE obj)
        {
            return _DbContext.FrzProcessRegistration_S(obj);
        }

        #region Obtener todos los saldos que son para verde proceso
        public List<FrzDiscardReceptionProcessCE> FrzDiscardReceptionProcess_Search(FrzDiscardReceptionProcessCE obj)
        {
            return _DbContext.FrzDiscardReceptionProcess_Search(obj);
        }
        #endregion

    }
}

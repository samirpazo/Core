using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzProcessRegistrationDetail_P(DataTableRequest obj)
        {
            return _DbContext.FrzProcessRegistrationDetail_P(obj);
        }

        #region Obtener todos los detalles de un pallet abastecido
        public List<FrzProcessRegistrationDetailCE> FrzProcessRegistrationDetail_Search(FrzProcessRegistrationDetailCE obj)
        {
            return _DbContext.FrzProcessRegistrationDetail_Search(obj);
        }
        #endregion


    }
}

using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzProcessRegistrationDetail_P(DataTableRequest obj);

        #region Obtener todos los detalles de un pallet abastecido
        List<FrzProcessRegistrationDetailCE> FrzProcessRegistrationDetail_Search(FrzProcessRegistrationDetailCE obj);
        #endregion

    }




}

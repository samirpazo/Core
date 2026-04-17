using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicEquipmentAccessory_P(DataTableRequest dt);
        #endregion

        List<TicEquipmentAccessoryCE> TicEquipmentAccessory_L(TicEquipmentAccessoryFilter flt);

        #region Historial
        List<TicAccessoryAssignmentHistoryCE> TicEquipmentAccessory_H(TicEquipmentAccessoryFilter flt);
        #endregion

    }
}

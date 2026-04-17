using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region Paginacion
        DataTableAdapter TicEquipmentCharacteristic_P(DataTableRequest dt);
        #endregion

    }
}

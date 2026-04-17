using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Guardar
        void GenCompany_Save(GenCompany obj);
        #endregion

        #region Paginación
        DataTableAdapter GenCompany_P(DataTableRequest dt);
        #endregion

        #region Buscar compañia por Ruc
        GenCompanyCE GenCompany_SearchByRuc(GenCompanyCE filter);
        #endregion
    }
}

using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicPhysicalItem_P(DataTableRequest dt);
        #endregion


        #region Guardar
        TicPhysicalItem TicPhysicalItem_Save(TicPhysicalItem obj);
        #endregion

    }
}

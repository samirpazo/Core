using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Paginado
        DataTableAdapter GenCampaignArea_P(DataTableRequest dt);
        #endregion

        #region Guardar campaña por área
        GenCampaignArea GenCampaignArea_Save(GenCampaignArea obj);
        #endregion

    }
}

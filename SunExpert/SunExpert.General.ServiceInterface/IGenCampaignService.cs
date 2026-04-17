using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region GenCampaing
        DataTableAdapter GenCampaignByPagination(DataTableRequest dt);
        GenCampaign GenCampaignInsert(GenCampaign cmp, int usrCreate);
        GenCampaign GenCampaignUpdate(GenCampaign cmp, int usrUpdate);
        #endregion
    }
}

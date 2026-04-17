using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltCheckList_P(DataTableRequest dtr);
        TltCheckList TltCheckList_S(TltCheckList obj);
    }
}

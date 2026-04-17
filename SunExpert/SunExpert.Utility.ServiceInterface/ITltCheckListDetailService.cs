using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltCheckListDetail_P(DataTableRequest dtr);
        TltCheckListDetail TltCheckListDetail_S(TltCheckListDetail obj);
    }
}

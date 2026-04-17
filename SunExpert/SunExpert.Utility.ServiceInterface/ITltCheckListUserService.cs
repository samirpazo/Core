using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltCheckListUser_P(DataTableRequest dtr);
        TltCheckListUser TltCheckListUser_S(TltCheckListUser obj);
    }
}

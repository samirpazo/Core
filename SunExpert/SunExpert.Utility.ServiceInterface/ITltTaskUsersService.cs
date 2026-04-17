using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltTaskUsers_P(DataTableRequest obj);
        TltTaskUsers TltTaskUsers_S(TltTaskUsers obj);
    }
}

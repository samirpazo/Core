using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltTaskProyectTarget_P(DataTableRequest obj);
        TltTaskProyectTarget TltTaskProyectTarget_Save(TltTaskProyectTarget obj);
    }
}

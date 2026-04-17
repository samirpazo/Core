using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenPropertySettings_P(DataTableRequest dt);
        void GenPropertySettings_Save(GenPropertySettings obj);
    }
}

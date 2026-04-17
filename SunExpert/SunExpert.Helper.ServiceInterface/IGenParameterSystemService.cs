using SunExpert.Helper.Domain;

namespace SunExpert.Helper.ServiceInterface
{
    public partial interface IGenParameterSystemService
    {
        ParameterSystemCE GetParameters();
        void LoadParameters();
    }
}

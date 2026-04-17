using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region 
        SecSignatureCircuitCE SecSignatureCircuit_GetByID(int sciID);
        #endregion
    }
}

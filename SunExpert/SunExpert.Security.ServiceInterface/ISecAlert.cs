using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.ServiceInterface
{
    public partial interface ISecurityService
    {
        #region SecTransaction
        DataTableAdapter SecAlert_P(DataTableRequest dt);
        SecTransactionCE SecTransaction_ByAlert(SecAlertCE obj);
        void SecAlert_Check();
        #endregion
    }
}

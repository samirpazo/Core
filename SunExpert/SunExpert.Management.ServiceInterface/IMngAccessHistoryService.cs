using System.Data;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngAccessHistory
        MngAccessHistoryCE MngAccessHistoryByPerson(MngAccessHistoryCE obj);
        DataTable MngAccessHistoryReport(MngAccessHistoryCE obj);
        #endregion
    }
}

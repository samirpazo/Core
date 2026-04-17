using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public void HmnEntryPersonBus_Log(HmnEntryPersonBus obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnEntryPersonBus_Log",
                    SqlHelper.SqlParameter("BtrID", obj.BtrID),
                    SqlHelper.SqlParameter("EpbDocumentNumber", obj.EpbDocumentNumber),
                    SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("EpbLatitude", obj.EpbLatitude),
                    SqlHelper.SqlParameter("EpbLongitude", obj.EpbLongitude)
            );
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnVacationsControlCE> HmnVacationsControl_P(HmnVacationsControlFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnVacationsControl_P",
                    SqlHelper.SqlParameter("PrsDocumentNumber", filter.PrsDocumentNumber),
                    SqlHelper.SqlParameter("PdsType", filter.PdsType),
                    SqlHelper.SqlParameter("VccSemOMonth", filter.VccSemOMonth),
                    SqlHelper.SqlParameter("VccDatePay", filter.VccDatePay)
            );

            List<HmnVacationsControlCE> list = ObjContext.Translate<HmnVacationsControlCE>(reader).ToList();

            return list;
        }
    }
}

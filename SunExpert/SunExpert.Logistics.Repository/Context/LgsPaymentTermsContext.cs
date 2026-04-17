using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public List<LgsPaymentTermsCE> LgsPaymentTerms_L(string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsPaymentTerms_L"
               , SqlHelper.SqlParameter("Search", search)
           );

            return ObjContext.Translate<LgsPaymentTermsCE>(reader).ToList();


        }
    }
}

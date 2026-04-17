using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public List<SleSaleProgramDetailCE> SleSaleProgramDetail_L(int SpgID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleSaleProgramDetail_L",
                    SqlHelper.SqlParameter("SpgID", SpgID)
                );

            List<SleSaleProgramDetailCE> list = ObjContext.Translate<SleSaleProgramDetailCE>(reader).ToList();

            return list;
        }
    }
}

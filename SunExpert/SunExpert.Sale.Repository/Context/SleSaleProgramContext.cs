using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleSaleProgram_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleSaleProgram_P",
                    SqlHelper.SqlParameter("Length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleSaleProgramCE> list = ObjContext.Translate<SleSaleProgramCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dtr.draw, list, rt);

            return da;
        }


        public List<SleSaleProgramCE> SleSaleProgram_L(int SpgWeek)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleSaleProgram_L",
                    SqlHelper.SqlParameter("SpgWeek", SpgWeek)
                );

            List<SleSaleProgramCE> list = ObjContext.Translate<SleSaleProgramCE>(reader).ToList();

            return list;
        }
    }
}

using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;
using SunExpert.Sale.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleCriteriaAdvance_P(DataTableRequest dtr)
        {
            SleCriteriaAdvanceCE usr = dtr.GetFilter<SleCriteriaAdvanceCE>();

            var reader = SqlHelper.ExecuteDataReader(this, "SleCriteriaAdvance_P",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText),
                SqlHelper.SqlParameter("Code", usr.Code)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleCriteriaAdvanceCE> list = ObjContext.Translate<SleCriteriaAdvanceCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dtr.draw, list, rt);
            return da;
        }
        public List<SUN_CRITERCOBRANZACE> SunCobranza_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "SUN_CRITERCOBRANZA_List");
            List<SUN_CRITERCOBRANZACE> list = ObjContext.Translate<SUN_CRITERCOBRANZACE>(reader).ToList();
            return list;
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public DataTableAdapter ExtSeal_P(DataTableRequest dtr)
        {
            ExtSealCE usr = dtr.GetFilter<ExtSealCE>();
            var reader = SqlHelper.ExecuteDataReader(this, "ExtSeal_CEP",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("TypeColor", usr.TypeColor)
                , SqlHelper.SqlParameter("TypeSeal", usr.TypeSeal)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtSealCE> list = ObjContext.Translate<ExtSealCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dtr.draw, list, rt);
            return da;
        }

        public List<ExtSealCE> ExtSeal_search(string SalNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "ExtSeal_search",
                SqlHelper.SqlParameter("@SalNumber", SalNumber)
                );

            List<ExtSealCE> list = ObjContext.Translate<ExtSealCE>(reader).ToList();

            return list;
        }
    }
}
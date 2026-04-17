using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<PrfTurnPresentationCE> PrfTurnPresentation_L(int TrnID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfTurnPresentation_L",
                  SqlHelper.SqlParameter("TrnID", TrnID)
                );

            List<PrfTurnPresentationCE> list = ObjContext.Translate<PrfTurnPresentationCE>(reader).ToList();

            return list;
        }


        public DataTableAdapter PrfTurnPresentation_P(DataTableRequest dtr)
        {
            PrfTurnPresentationCE trp = dtr.GetFilter<PrfTurnPresentationCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfTurnPresentation_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("TypeArea", trp.TypeArea)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfTurnPresentationCE> list = ObjContext.Translate<PrfTurnPresentationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }

    }
}

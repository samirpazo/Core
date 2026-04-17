using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrintLabel_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "PrfPrintLabelCE_P",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText)
                //SqlHelper.SqlParameter("MiFiltro",usr.LayID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            //Corregin
            List<PrfPrintLabelCE> list = ObjContext.Translate<PrfPrintLabelCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public DataTableAdapter ListPrintLabel_P(DataTableRequest dtr)
        {
            PrfPrintLabelFilter filter = dtr.GetFilter<PrfPrintLabelFilter>();

            var reader = SqlHelper.ExecuteDataReader(this, "PrfListPrintLabel_P",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText),
                SqlHelper.SqlParameter("TypeDestiny", filter.TypeDestiny),
                SqlHelper.SqlParameter("TypeProcessingPlant", filter.TypeProcessingPlant),
                SqlHelper.SqlParameter("TypeLineProcess", filter.TypeLineProcess)

                //SqlHelper.SqlParameter("MiFiltro",usr.LayID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            //Corregin
            List<PrfPrintLabelCE> list = ObjContext.Translate<PrfPrintLabelCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}

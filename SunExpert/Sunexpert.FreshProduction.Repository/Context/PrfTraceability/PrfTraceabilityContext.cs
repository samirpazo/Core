using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Traceability Europa - Paginated
        public DataTableAdapter PrfTraceabilityEur_P(DataTableRequest dt)
        {
            PrfTraceabilityEuropaCE obj = dt.GetFilter<PrfTraceabilityEuropaCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTraceabilityEur_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFinal", obj.cDateFinal)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfTraceabilityEuropaCE> list = ObjContext.Translate<PrfTraceabilityEuropaCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Traceability Europa - Search
        public PrfTraceabilityEuropaCE PrfTraceabilityEur_S(PrfTraceabilityEuropaCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTraceabilityEur_S"
                , SqlHelper.SqlParameter("PltID", obj.PltID)
            );

            return ObjContext.Translate<PrfTraceabilityEuropaCE>(reader).FirstOrDefault();
        }
        #endregion
    }
}

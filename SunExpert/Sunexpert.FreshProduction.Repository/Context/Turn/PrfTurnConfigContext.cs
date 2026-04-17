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
        #region Turn Config - Paginated
        public DataTableAdapter PrfTurnConfig_P(DataTableRequest dt)
        {
            PrfTurnConfigCE obj = dt.GetFilter<PrfTurnConfigCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTurnConfig_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfTurnConfigCE> list = ObjContext.Translate<PrfTurnConfigCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #region Paginacion Empaquetadores
        public DataTableAdapter PrfPackers_P(DataTableRequest dt)
        {
            PrfPackersCE obj = dt.GetFilter<PrfPackersCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPackers_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreaID", obj.AreaID)
                , SqlHelper.SqlParameter("NtpFullName", obj.NtpFullName)
                , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                , SqlHelper.SqlParameter("PstID", obj.PstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfPackersCE> list = ObjContext.Translate<PrfPackersCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion
    }
}

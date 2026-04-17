using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        #region Transport Config Coste
        #region Transport Config Coste - Paginated
        public DataTableAdapter TasTransportConfigCoste_P(DataTableRequest dt)
        {

            TasTransportCosteCE obj = dt.GetFilter<TasTransportCosteCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTransportCoste_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeZonLocation", obj.TypeZonLocation)
                , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasTransportCosteCE> list = ObjContext.Translate<TasTransportCosteCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        #endregion
    }
}

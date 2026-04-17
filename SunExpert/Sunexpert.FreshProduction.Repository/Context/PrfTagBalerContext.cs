using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Paginación
        public DataTableAdapter PrfTagBaler_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfTagBaler_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfTagBalerCE> list = ObjContext.Translate<PrfTagBalerCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        #endregion


        #region Buscar por persona y presentación
        public PrfTagBalerCE PrfTagBaler_Search(PrfTagBalerCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfTagBaler_Search",
                    SqlHelper.SqlParameter("TrpID", obj.TrpID),
                    SqlHelper.SqlParameter("PrsID", obj.PrsID)
                );

            PrfTagBalerCE dta = ObjContext.Translate<PrfTagBalerCE>(reader).FirstOrDefault();
            return dta;
        }
        #endregion
    }
}

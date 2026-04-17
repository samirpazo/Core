using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Paginado
        public DataTableAdapter FrzSamplingLocationSelection_P(DataTableRequest dt)
        {

            FrzSamplingLocationSelectionCE usr = dt.GetFilter<FrzSamplingLocationSelectionCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzSamplingLocationSelection_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzSamplingLocationSelectionCE> list = ObjContext.Translate<FrzSamplingLocationSelectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion


        #region Listar los lugares de muestra seleccíón
        public List<FrzSamplingLocationSelectionCE> FrzSamplingLocationSelection_L(FrzSamplingLocationSelectionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzSamplingLocationSelection_L",
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzSamplingLocationSelectionCE> list = ObjContext.Translate<FrzSamplingLocationSelectionCE>(reader).ToList();

            return list;
        }
        #endregion


    }
}

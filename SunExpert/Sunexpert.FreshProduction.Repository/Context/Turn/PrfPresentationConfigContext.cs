using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Paginacion
        public DataTableAdapter PrfPresentationConfig_P(DataTableRequest dt)
        {
            PrfPresentationConfigFilter usr = dt.GetFilter<PrfPresentationConfigFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfPresentationConfig_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypePresentationPacking", usr.TypePresentationPacking)
                , SqlHelper.SqlParameter("TypeBoxPresentation", usr.TypeBoxPresentation)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfPresentationConfigCE> list = ObjContext.Translate<PrfPresentationConfigCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

        #region Listado de Presentacion Config
        public List<PrfPresentationConfigCE> PrfPresentationConfig_List(string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfPresentationConfig_L"
                 , SqlHelper.SqlParameter("Search", search));
            List<PrfPresentationConfigCE> list = ObjContext.Translate<PrfPresentationConfigCE>(reader).ToList();
            return list;
        }
        #endregion
    }
}

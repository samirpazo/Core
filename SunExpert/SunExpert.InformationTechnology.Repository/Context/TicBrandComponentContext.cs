using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicBrandComponent_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicBrandComponent_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicBrandComponentCE> list = ObjContext.Translate<TicBrandComponentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar y buscar
        public List<TicBrandComponentCE> TicBrandComponent_L(TicBrandComponentFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicBrandComponent_L"
                    , SqlHelper.SqlParameter("TypeComponent", fil.TypeComponent)
                    , SqlHelper.SqlParameter("Search", fil.Search)
                );

            List<TicBrandComponentCE> list = ObjContext.Translate<TicBrandComponentCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}

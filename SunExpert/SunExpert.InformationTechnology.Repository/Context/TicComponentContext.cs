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
        public DataTableAdapter TicComponent_P(DataTableRequest dt)
        {

            TicComponentFilter fil = dt.GetFilter<TicComponentFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicComponent_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CptStatus", fil.CptStatus)
                , SqlHelper.SqlParameter("TypeBrand", fil.TypeBrand)
                , SqlHelper.SqlParameter("TypeComponent", fil.TypeComponent)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicComponentCE> list = ObjContext.Translate<TicComponentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar y buscar
        public List<TicComponentCE> TicComponent_L(TicComponentFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "TicComponent_L"
               , SqlHelper.SqlParameter("TypeComponent", fil.TypeComponent)
               , SqlHelper.SqlParameter("TypeBrand", fil.TypeBrand)
               , SqlHelper.SqlParameter("Search", fil.Search)
           );

            List<TicComponentCE> list = ObjContext.Translate<TicComponentCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}

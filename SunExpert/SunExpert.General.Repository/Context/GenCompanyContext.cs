using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Paginación
        public DataTableAdapter GenCompany_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenCompany_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenCompanyCE> list = ObjContext.Translate<GenCompanyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Buscar compañia por Ruc
        public GenCompanyCE GenCompany_SearchByRuc(GenCompanyCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenCompany_SearchByRuc"
                    , SqlHelper.SqlParameter("CpyRuc", filter.CpyRuc)
                );

            GenCompanyCE dta = ObjContext.Translate<GenCompanyCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion


    }
}

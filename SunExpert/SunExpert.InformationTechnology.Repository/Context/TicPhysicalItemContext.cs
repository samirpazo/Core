using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicPhysicalItem_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicPhysicalItem_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicPhysicalItemCE> list = ObjContext.Translate<TicPhysicalItemCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

    }
}

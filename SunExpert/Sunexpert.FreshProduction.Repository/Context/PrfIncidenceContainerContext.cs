using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfIncidenceContainerByPagination(DataTableRequest dt)
        {
            PrfIncidenceContainerCE usr = dt.GetFilter<PrfIncidenceContainerCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfIncidenceContainer_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfIncidenceContainerCE> list = ObjContext.Translate<PrfIncidenceContainerCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<PrfContainer> Container_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfContainer_List");
            List<PrfContainer> list = ObjContext.Translate<PrfContainer>(reader).ToList();
            return list;
        }

    }
}


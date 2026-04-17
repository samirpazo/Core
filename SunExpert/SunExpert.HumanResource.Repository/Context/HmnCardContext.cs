using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnCardByPagination(DataTableRequest dt, HmnCardCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngCardWorker_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)

               , SqlHelper.SqlParameter("CmpID", 0)
               , SqlHelper.SqlParameter("PayrollID", 0)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("PstID", 0)
               , SqlHelper.SqlParameter("WkrID", 0)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnCardCE> list = ObjContext.Translate<HmnCardCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}

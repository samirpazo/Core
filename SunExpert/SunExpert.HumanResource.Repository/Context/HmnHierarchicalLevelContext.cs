using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnHierarchicalLevelCE> HmnHierarchicalLevel_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHierarchicalLevel_L"
           );
            List<HmnHierarchicalLevelCE> list = ObjContext.Translate<HmnHierarchicalLevelCE>(reader).ToList();

            return list;
        }
        public DataTableAdapter HmnHierarchicalLevel_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHierarchicalLevel_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
           //, SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
           //, SqlHelper.SqlParameter("AreID", obj.AreID)
           //, SqlHelper.SqlParameter("NoAssigned", NoAssigned)
           //, SqlHelper.SqlParameter("BieID", obj.BieID)
           //, SqlHelper.SqlParameter("CmpID", obj.CmpID)
           //, SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
           //, SqlHelper.SqlParameter("GngID", obj.GngID)
           //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHierarchicalLevelCE> list = ObjContext.Translate<HmnHierarchicalLevelCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}

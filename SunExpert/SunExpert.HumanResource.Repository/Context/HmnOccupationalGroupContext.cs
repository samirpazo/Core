using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnOccupationalGroupCE> HmnOccupationalGroup_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnOccupationalGroup_L"
           );
            List<HmnOccupationalGroupCE> list = ObjContext.Translate<HmnOccupationalGroupCE>(reader).ToList();

            return list;
        }
        public DataTableAdapter HmnOccupationalGroup_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnOccupationalGroup_P"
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

            List<HmnOccupationalGroupCE> list = ObjContext.Translate<HmnOccupationalGroupCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}

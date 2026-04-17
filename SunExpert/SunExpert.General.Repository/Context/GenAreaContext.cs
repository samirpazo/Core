using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public DataTableAdapter GenArea_P(DataTableRequest dt)
        {//
            GenAreaCE filter = dt.GetFilter<GenAreaCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenArea_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeArea", filter.TypeArea)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenAreaCE> list = ObjContext.Translate<GenAreaCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTable GenArea_R(GenAreaCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenArea_R"

                 //, SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public List<GenAreaCE> GenArea_List(byte TypeArea, string Search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenArea_List"
                , SqlHelper.SqlParameter("TypeArea", TypeArea)
                 , SqlHelper.SqlParameter("Search", Search)
            );
            List<GenAreaCE> list = ObjContext.Translate<GenAreaCE>(reader).ToList();
            return list;

        }
        public DataTable GenArea_SaveMassive(GenAreaCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenArea_SaveMassive"
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                 , SqlHelper.SqlParameter("IdScire", obj.IdScire)
                 , SqlHelper.SqlParameter("AreName", obj.AreName)
                 , SqlHelper.SqlParameter("AreAbbreviation", obj.AreAbbreviation)
                 , SqlHelper.SqlParameter("TypeAreName", obj.TypeAreName)
                 , SqlHelper.SqlParameter("AreAcronym", obj.AreAcronym)
                 , SqlHelper.SqlParameter("PstManagerID", obj.PstManagerID)
                 , SqlHelper.SqlParameter("PstBossID", obj.PstBossID)
                 , SqlHelper.SqlParameter("AreParentID", obj.AreParentID)
                 , SqlHelper.SqlParameter("PstResponsibleID", obj.PstResponsibleID)
                 , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                 , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );
            DataTable tb = new DataTable();
            tb.Load(reader);
             return tb;
        }
    }
}

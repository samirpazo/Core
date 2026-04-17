using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasSubSectorByPagination(DataTableRequest dt)
        {
            TasSubSectorCE usr = dt.GetFilter<TasSubSectorCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasSubSectorCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("StrID", usr.StrID)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasSubSectorCE> list = ObjContext.Translate<TasSubSectorCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<TasSubSector> SubSector_List(int StrID)
        {
            //ZonID = 14;
            // Search ="Sub Zona";
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasSubSector_List",
                SqlHelper.SqlParameter("@StrID", StrID)
                );
            List<TasSubSector> list = ObjContext.Translate<TasSubSector>(reader).ToList();
            return list;
        }

    }
}

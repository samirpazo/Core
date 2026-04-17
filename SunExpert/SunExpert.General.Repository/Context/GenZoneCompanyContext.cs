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
        public DataTableAdapter GenZoneCompany_P(DataTableRequest dt)
        {
            //  GenAreaCE filter = dt.GetFilter<GenAreaCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenZoneCompany_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenZoneCompanyCE> list = ObjContext.Translate<GenZoneCompanyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        //inicio ingrid
        public DataTable GenZoneCompanyReportReceive()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenZoneCompanyCE_Report");
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        //fin ingrid
    }
}
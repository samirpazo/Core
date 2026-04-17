using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAssignBusPerson_P(DataTableRequest dt)
        {
            HmnAssignBusPersonCE obj = dt.GetFilter<HmnAssignBusPersonCE>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAssignBusPerson_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("BscID", obj.BscID)
               , SqlHelper.SqlParameter("AbpStartDate", obj.AbpStartDate)
               , SqlHelper.SqlParameter("AbpEndDate", obj.AbpEndDate)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAssignBusPersonCE> list = ObjContext.Translate<HmnAssignBusPersonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<HmnAssignBusPersonCE> HmnAssignBusPerson_ExportToExcel(HmnAssignBusPerson dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAssignBusPerson_ExportToExcel"
               , SqlHelper.SqlParameter("BscID", dt.BscID)
               , SqlHelper.SqlParameter("AbpStartDate", dt.AbpStartDate)
               , SqlHelper.SqlParameter("AbpEndDate", dt.AbpEndDate)

           );

            List<HmnAssignBusPersonCE> list = ObjContext.Translate<HmnAssignBusPersonCE>(reader).ToList();
            return list;
        }
    }
}

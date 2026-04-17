using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnVaccineByPagination(DataTableRequest dt, HmnVaccineCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnVaccineCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("TypeVaccine", obj.TypeVaccine)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnVaccineCE> list = ObjContext.Translate<HmnVaccineCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public HmnVaccineCE HmnVaccineCERecord(HmnVaccineCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnVaccineCE_S"
                , SqlHelper.SqlParameter("VacID", obj.VacID)
            );
            return ObjContext.Translate<HmnVaccineCE>(reader).FirstOrDefault();
        }
        public HmnVaccineCE HmnVaccineCE_Vaccine(HmnVaccineCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnVaccineCE_Vaccine"
                , SqlHelper.SqlParameter("VacID", obj.VacID)
            );
            return ObjContext.Translate<HmnVaccineCE>(reader).FirstOrDefault();
        }
        public DataTable HmnVaccineReportReceive()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnVaccineCE_Report");
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}

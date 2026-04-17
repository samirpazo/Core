using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public DataTableAdapter MngParkingPermitRegister_P(DataTableRequest dt)
        {
            MngParkingPermitRegisterCE obj = dt.GetFilter<MngParkingPermitRegisterCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "ParkingPermitRegister_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            //, SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngParkingPermitRegisterCE> list = ObjContext.Translate<MngParkingPermitRegisterCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public DataTable ReportPDF(MngParkingPermitRegisterCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "CRP_MngParkingPermitRegister"
                   , SqlHelper.SqlParameter("Date", obj.Date)
               );

            //List<LgsReferralGuideCE> list = ObjContext.Translate<LgsReferralGuideCE>(reader).ToList();

            //return list;
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}

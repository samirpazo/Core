using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngProgrammingVehicle
        public MngProgrammingVehicleCE MngProgrammingVehicleCERecord(MngProgrammingVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngProgrammingVehicleCE_S"
                , SqlHelper.SqlParameter("PrgID", obj.PrgID)
            );

            return ObjContext.Translate<MngProgrammingVehicleCE>(reader).FirstOrDefault();
        }
        public DataTableAdapter MngProgrammingVehicleCEPagination(DataTableRequest dt)
        {
            MngProgrammingVehicleCE obj = dt.GetFilter<MngProgrammingVehicleCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngProgrammingVehicleCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("VehID", obj.VehID)
                , SqlHelper.SqlParameter("PrgTravelInitDate", obj.PrgTravelInitDate, SqlDbType.Date)
                , SqlHelper.SqlParameter("PrgTravelEndDate", obj.PrgTravelEndDate, SqlDbType.Date)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngProgrammingVehicleCE> list = ObjContext.Translate<MngProgrammingVehicleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public DataTableAdapter MngProgrammingVehicleCEControlPagination(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngProgrammingVehicleCE_Control"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngProgrammingVehicleCE> list = ObjContext.Translate<MngProgrammingVehicleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public DataTable MngProgrammingVehicleCEReport(MngProgrammingVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngProgrammingVehicleCE_R"
                , SqlHelper.SqlParameter("VehID", obj.VehID)
                , SqlHelper.SqlParameter("PrgTravelInitDate", obj.PrgTravelInitDate, SqlDbType.Date)
                , SqlHelper.SqlParameter("PrgTravelEndDate", obj.PrgTravelEndDate, SqlDbType.Date)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

    }
}

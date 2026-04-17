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
        #region MngVehicle
        public MngVehicleCE MngVehicleCERecord(MngVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngVehicleCE_S"
                , SqlHelper.SqlParameter("VehID", obj.VehID)
            );

            return ObjContext.Translate<MngVehicleCE>(reader).FirstOrDefault();
        }
        public DataTableAdapter MngVehicleCEPagination(DataTableRequest dt)
        {
            MngVehicleCE obj = dt.GetFilter<MngVehicleCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngVehicleCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", obj.searchText)
                , SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
                , SqlHelper.SqlParameter("SpcID", obj.SpcID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngVehicleCE> list = ObjContext.Translate<MngVehicleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public List<MngVehicleCE> MngVehicleCEList(MngVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngVehicleCE_L"
                , SqlHelper.SqlParameter("TypeOperation", obj.SecStatus) // 1: Todos secstatus = 1, 2:Solo Programables
            );
            List<MngVehicleCE> list = ObjContext.Translate<MngVehicleCE>(reader).ToList();

            return list;
        }

        public DataTable MngVehicle_R(MngVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngVehicleCE_R"

                 , SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public MngVehicleCE MngVehicleCE_searchVehPlate(MngVehicleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngVehicleCE_searchVehPlate"
                , SqlHelper.SqlParameter("VehPlate", obj.VehPlate)
            );

            return ObjContext.Translate<MngVehicleCE>(reader).FirstOrDefault();
        }

        #endregion

    }
}

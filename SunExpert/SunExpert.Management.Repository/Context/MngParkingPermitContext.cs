using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public DataTableAdapter MngParkingPermitPagination(DataTableRequest dt)
        {
            MngParkingPermitCE obj = dt.GetFilter<MngParkingPermitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngParkingPermitCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngParkingPermitCE> list = ObjContext.Translate<MngParkingPermitCE>(reader).ToList();
            if (list != null)
            {
                foreach (var item in list)
                {
                    item.ListVehicle = getListVehicleDetail(item);
                }
            }

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public List<MngParkingPermitVehiclesCE> getListVehicleDetail(MngParkingPermitCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngParkingPermitVehicleDetail_P"
                , SqlHelper.SqlParameter("PkpID", item.PkpID)

            );

            List<MngParkingPermitVehiclesCE> ListVehicle = ObjContext.Translate<MngParkingPermitVehiclesCE>(reader).ToList();
            return ListVehicle;
        }

        public MngParkingPermitCE ValidateAccess(MngParkingPermitCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngParkingPermitCE_Validate"
                , SqlHelper.SqlParameter("PrsDocumentNumber", dt.PrsDocumentNumber)
                , SqlHelper.SqlParameter("TypeImcome", dt.TypeImcome)
                , SqlHelper.SqlParameter("LicensePlate", dt.LicensePlate)
            );

            MngParkingPermitCE access = ObjContext.Translate<MngParkingPermitCE>(reader).FirstOrDefault();
            return access;
        }

        public MngParkingPermitCE MngParkingPermit_Document(MngParkingPermitCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngParkingPermitCE_Document"
                , SqlHelper.SqlParameter("PrsDocumentNumber", dt.PrsDocumentNumber)

            );

            MngParkingPermitCE access = ObjContext.Translate<MngParkingPermitCE>(reader).FirstOrDefault();
            if (access != null)
            {
                access.ListVehicle = getListVehicleDetail(access);
            }
            return access;
        }
    }
}

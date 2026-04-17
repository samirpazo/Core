using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Filter;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public DataTableAdapter MngRoomReservation_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<MngRoomReservationFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "MngRoomReservation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("RsvDateBegin", filter.RsvDateBegin)
                , SqlHelper.SqlParameter("RsvDateEnd", filter.RsvDateEnd)
                , SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
                , SqlHelper.SqlParameter("NtpID", filter.NtpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngRoomReservationCE> list = ObjContext.Translate<MngRoomReservationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<MngRoomReservationCE> MngRoomReservation_L(MngRoomReservationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngRoomReservation_L",
                     SqlHelper.SqlParameter("RsvDate", obj.RsvDate)
                );
            List<MngRoomReservationCE> list = ObjContext.Translate<MngRoomReservationCE>(reader).ToList();

            return list;
        }
    }
}

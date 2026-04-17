using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAttendanceRemote_P(DataTableRequest dt)
        {
            HmnAttendanceRemoteFilter obj = dt.GetFilter<HmnAttendanceRemoteFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("RtwID", obj.RtwID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAttendanceRemoteCE> list = ObjContext.Translate<HmnAttendanceRemoteCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }

        public List<HmnRemoteWorkCE> HmnAttendanceRemote_List(HmnRemoteWorkCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_List",
                     SqlHelper.SqlParameter("NtpID", obj.NtpID)
                );
            List<HmnRemoteWorkCE> list = ObjContext.Translate<HmnRemoteWorkCE>(reader).ToList();

            return list;
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListApproval(HmnRemoteWorkCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_ListApproval",
                     SqlHelper.SqlParameter("UsrID", obj.UsrID)
                    ,SqlHelper.SqlParameter("Search", obj.Search)
                );
            List<HmnRemoteWorkCE> list = ObjContext.Translate<HmnRemoteWorkCE>(reader).ToList();

            return list;
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListValidation(HmnRemoteWorkCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_ListValidation",
                     SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("Search", obj.Search)
                );
            List<HmnRemoteWorkCE> list = ObjContext.Translate<HmnRemoteWorkCE>(reader).ToList();

            return list;
        }
        public List<HmnAttendanceRemoteCE> HmnAttendanceRemote_ListMarking(HmnAttendanceRemoteCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_ListMarking",
                     SqlHelper.SqlParameter("RtwID", obj.RtwID)
                );
            List<HmnAttendanceRemoteCE> list = ObjContext.Translate<HmnAttendanceRemoteCE>(reader).ToList();

            return list;
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_SeeValidations(HmnRemoteWorkCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnAttendanceRemote_SeeValidations"
                //, SqlHelper.SqlParameter("UsrID", requestID)
            );
            List<HmnRemoteWorkCE> list = ObjContext.Translate<HmnRemoteWorkCE>(reader).ToList();

            return list;
        }
    }
}

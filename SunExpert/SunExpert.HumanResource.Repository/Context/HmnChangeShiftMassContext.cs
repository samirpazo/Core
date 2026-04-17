using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnChangeShiftMass_P(DataTableRequest dt)
        {
            HmnChangeShiftMassFilter obj = dt.GetFilter<HmnChangeShiftMassFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnChangeShiftMass_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnChangeShiftMassCE> list = ObjContext.Translate<HmnChangeShiftMassCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        public HmnChangeShiftMassCE HmnChangeShiftMass_S(HmnChangeShiftMassCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                 this
                 , "HmnChangeShiftMass_U"
                 , SqlHelper.SqlParameter("AgtID", obj.AgtID)
                 , SqlHelper.SqlParameter("SdwID", obj.SdwID)
                 , SqlHelper.SqlParameter("TypeTurnoEdit", obj.TypeTurnoEdit)
                 , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                 , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
             );

            HmnChangeShiftMassCE data = ObjContext.Translate<HmnChangeShiftMassCE>(reader).FirstOrDefault();
            return data;
        }

    }
}

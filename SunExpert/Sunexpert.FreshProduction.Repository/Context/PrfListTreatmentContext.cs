using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Treatment - Paginated
        public DataTableAdapter ListTreatment_P(DataTableRequest dt)
        {
            //PrfReceptionFreshCE filter = dt.GetFilter<PrfReceptionFreshCE>();
            PrfTreatmentFilter obj = dt.GetFilter<PrfTreatmentFilter>();
            //if (obj.cState == 2) { obj.cState = 0; }

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTreatmentDet_p"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
             );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TreatmentCE> list = ObjContext.Translate<TreatmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion
        #region treatment
        public List<TreatmentCE> ListTreatment_U(PrfTreatmentFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTreatmentDet_U"
                , SqlHelper.SqlParameter("TnkID", obj.TnkID)
                , SqlHelper.SqlParameter("TnkHourEntry", obj.TnkHourEntry)
                , SqlHelper.SqlParameter("TnkHourExit", obj.TnkHourExit)
                , SqlHelper.SqlParameter("DateEndCooling", obj.DateEndCooling)
            );

            return ObjContext.Translate<TreatmentCE>(reader).ToList();
        }
        #endregion
    }
}

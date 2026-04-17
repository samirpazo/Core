using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnCasualtyList_P(DataTableRequest dt)
        {
            HmnAgreementFilter obj = dt.GetFilter<HmnAgreementFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnCasualtyList_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("AgtBeginDate", obj.AgtBeginDate)
               , SqlHelper.SqlParameter("AgtEndDate", obj.AgtEndDate)
               , SqlHelper.SqlParameter("TypeOccupationalCategory", obj.TypeOccupationalCategory)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("AgtStatus", obj.AgtStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAgreementCE> list = ObjContext.Translate<HmnAgreementCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
    }
}




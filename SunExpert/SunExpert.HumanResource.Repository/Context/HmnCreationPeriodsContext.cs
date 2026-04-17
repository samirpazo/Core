using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {

        public DataTableAdapter HmnCreationPeriods_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<HmnCreationPeriodsFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "HmnCreationPeriods_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PdsType", filter.PdsType)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnCreationPeriodsCE> list = ObjContext.Translate<HmnCreationPeriodsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<HmnCreationPeriods> HmnCreationPeriods_L(byte type, int? year)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnCreationPeriods_L"
                    , SqlHelper.SqlParameter("type", type)
                    , SqlHelper.SqlParameter("year", year)
                );

            List<HmnCreationPeriods> list = ObjContext.Translate<HmnCreationPeriods>(reader).ToList();

            return list;
        }
    }
}




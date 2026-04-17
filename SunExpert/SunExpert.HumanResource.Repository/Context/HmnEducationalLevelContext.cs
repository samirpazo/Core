using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnEducationalLevel> HmnEducationalLevel_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
            "HmnEducationalLevel_L"
            //,SqlHelper.SqlParameter("", )
               );

            List<HmnEducationalLevel> list = ObjContext.Translate<HmnEducationalLevel>(reader).ToList();

            return list;
        }

        public DataTableAdapter HmnEducationalLevel_P(DataTableRequest dtr)
        {
            //var filter = dtr.GetFilter<PrfScaffoldFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnEducationalLevel_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
            //SqlHelper.SqlParameter("ScfCode", filter.ScfCode)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnEducationalLevelCE> list = ObjContext.Translate<HmnEducationalLevelCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }


    }
}

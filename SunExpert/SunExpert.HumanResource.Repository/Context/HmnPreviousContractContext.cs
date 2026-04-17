using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnPreviousContract_P(DataTableRequest dt)
        {
            HmnPreviousContractFilter flt = dt.GetFilter<HmnPreviousContractFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnPreviousContract_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("RtwID", flt.RtwID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnPreviousContractCE> list = ObjContext.Translate<HmnPreviousContractCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
    }
}

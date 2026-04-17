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
        /*HmnPreRegisterPerson*/

        public DataTableAdapter HmnPreRegisterPerson_P(DataTableRequest dt)
        {
            HmnPreRegisterPersonFilter obj = dt.GetFilter<HmnPreRegisterPersonFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnPreRegisterPerson_P"
                     , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                    , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                    , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<HmnPreRegisterPersonCE> list = ObjContext.Translate<HmnPreRegisterPersonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

    }
}

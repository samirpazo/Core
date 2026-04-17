using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnPersonnelNotSubjects_P(DataTableRequest dt)
        {
            //var filter = dt.GetFilter<TicEquipmentFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "HmnPersonnelNotSubjects_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnPersonnelNotSubjectsCE> list = ObjContext.Translate<HmnPersonnelNotSubjectsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<HmnPersonnelNotSubjects> HmnPersonnelNotSubjects_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnPersonnelNotSubjects_L"
                );

            List<HmnPersonnelNotSubjects> list = ObjContext.Translate<HmnPersonnelNotSubjects>(reader).ToList();

            return list;
        }
    }
}

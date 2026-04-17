using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        public DataTableAdapter TicTaskCondition_P(DataTableRequest dt)
        {
            TicTaskConditionFilter filter = dt.GetFilter<TicTaskConditionFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicTaskCondition_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TskID", filter.TskID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicTaskConditionCE> list = ObjContext.Translate<TicTaskConditionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TicTaskConditionCE> TicTaskCondition_L(TicTaskConditionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TicTaskCondition_L",
                     SqlHelper.SqlParameter("TskID", obj.TskID)
                );
            List<TicTaskConditionCE> list = ObjContext.Translate<TicTaskConditionCE>(reader).ToList();

            return list;
        }
    }
}

using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasRawMaterialAnalysis_P(DataTableRequest dtr)
        {

           //TasProgrammingStorageMaquilaFilter obj = dtr.GetFilter<TasProgrammingStorageMaquilaFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasRawMaterialAnalysis_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasRawMaterialAnalysisCE> list = ObjContext.Translate<TasRawMaterialAnalysisCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}

using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasRawMaterialAnalysisDetail_P(DataTableRequest dtr)
        {

            TasRawMaterialAnalysisDetailFilter obj = dtr.GetFilter<TasRawMaterialAnalysisDetailFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasRawMaterialAnalysisDetail_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("RmnID", obj.RmnID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasRawMaterialAnalysisDetailCE> list = ObjContext.Translate<TasRawMaterialAnalysisDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}

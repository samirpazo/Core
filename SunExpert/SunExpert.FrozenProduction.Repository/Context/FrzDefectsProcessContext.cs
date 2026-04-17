using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzDefectsProcess_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzDefectsProcess_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzDefectsProcessCE> list = ObjContext.Translate<FrzDefectsProcessCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<FrzDefectsProcessCE> FrzDefectsProcess_L(FrzDefectsProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDefectsProcess_L",
                     SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                     ,SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
                );
            List<FrzDefectsProcessCE> list = ObjContext.Translate<FrzDefectsProcessCE>(reader).ToList();

            return list;
        }
    }
}

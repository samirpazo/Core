using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzConfigTunnelStatus_P(DataTableRequest dt)
        {
            FrzConfigTunnelStatusCE usr = dt.GetFilter<FrzConfigTunnelStatusCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzConfigTunnelStatus_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzConfigTunnelStatusCE> list = ObjContext.Translate<FrzConfigTunnelStatusCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        //public List<FrzConfigTunnelStatusCE> FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj)
        //{
        //    var reader = SqlHelper.ExecuteDataReader(
        //       this
        //       , "FrzConfigTunnelStatus_L"
        //       , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
        //       );

        //    return ObjContext.Translate<FrzConfigTunnelStatusCE>(reader).ToList();
        //}
    }
}

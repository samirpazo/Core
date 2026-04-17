using System.Data;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTable FrzReportKardexMaduration(FrzReportKardexMadurationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this, "FrzReportKardexMaduration"
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}

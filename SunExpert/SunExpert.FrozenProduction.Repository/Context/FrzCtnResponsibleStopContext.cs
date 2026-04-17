using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCtnResponsibleStop_P(DataTableRequest dt)
        {
            FrzCtnResponsibleStopCE usr = dt.GetFilter<FrzCtnResponsibleStopCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnResponsibleStop_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCtnResponsibleStopCE> list = ObjContext.Translate<FrzCtnResponsibleStopCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzCtnResponsibleStopCE> FrzCtnResponsibleStop_L(FrzCtnResponsibleStopCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnResponsibleStop_L"
               /* , SqlHelper.SqlParameter("CrpID", obj.CrpID)*/
               );

            return ObjContext.Translate<FrzCtnResponsibleStopCE>(reader).ToList();
        }


    }
}

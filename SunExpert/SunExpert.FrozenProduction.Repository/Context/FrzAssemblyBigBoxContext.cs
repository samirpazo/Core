using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzAssemblyBigBox_P(DataTableRequest dt)
        {
            FrzAssemblyBigBoxCE usr = dt.GetFilter<FrzAssemblyBigBoxCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzAssemblyBigBox_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("typeArmed", usr.typeArmed)
                , SqlHelper.SqlParameter("PliID", usr.PliID)
                , SqlHelper.SqlParameter("DateBegin", usr.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", usr.DateEnd));
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzAssemblyBigBoxCE> list = ObjContext.Translate<FrzAssemblyBigBoxCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public FrzAssemblyBigBoxCE getFrzAssemblyBigBox(FrzAssemblyBigBox fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzAssemblyBigBox_S"
                , SqlHelper.SqlParameter("AbbID", fas.AbbID));

            FrzAssemblyBigBoxCE list = ObjContext.Translate<FrzAssemblyBigBoxCE>(reader).FirstOrDefault();
            reader.NextResult();
            if (list != null)
            {
                list.FrzAssemblyBigBoxDetails = ObjContext.Translate<FrzAssemblyBigBoxDetail>(reader).ToList();
                reader.NextResult();
            }
            return list;
        }
    }
}

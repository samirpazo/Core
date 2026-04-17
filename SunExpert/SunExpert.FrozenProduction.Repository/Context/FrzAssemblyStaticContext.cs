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
        public DataTableAdapter FrzAssemblyStatic_P(DataTableRequest dt)
        {
            FrzAssemblyStaticCE fas = dt.GetFilter<FrzAssemblyStaticCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnAssemblyStatic_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)


                , SqlHelper.SqlParameter("FasStatus", fas.FasStatus)
                , SqlHelper.SqlParameter("DateBegin", fas.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", fas.DateEnd)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzAssemblyStaticCE> list = ObjContext.Translate<FrzAssemblyStaticCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public FrzAssemblyStatic getFrzAssemblyStatic(FrzAssemblyStatic fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnAssemblyStatic_S"
                , SqlHelper.SqlParameter("FasID", fas.FasID));

            FrzAssemblyStatic list = ObjContext.Translate<FrzAssemblyStatic>(reader).FirstOrDefault();
            reader.NextResult();
            if (list != null)
            {
                list.DataWeightBags = ObjContext.Translate<FrzWeightBagStatic>(reader).ToList();
                reader.NextResult();
            }
            return list;
        }

        public List<FrzAssemblyStaticQrCE> FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
           , "FrzCtnAssemblyStatic_GetQr"
           , SqlHelper.SqlParameter("FasID", obj.FasID)

           );

            return ObjContext.Translate<FrzAssemblyStaticQrCE>(reader).ToList();
        }
        public FrzAssemblyStaticCE getCorrelative(FrzAssemblyStatic fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnAssemblyStatic_getCorrelative"
                );

            return ObjContext.Translate<FrzAssemblyStaticCE>(reader).FirstOrDefault();
            //reader.NextResult();
            //if (list != null)
            //{
            //    list.DataWeightBags = ObjContext.Translate<FrzWeightBagStatic>(reader).ToList();
            //    reader.NextResult();
            //}

        }

    }
}

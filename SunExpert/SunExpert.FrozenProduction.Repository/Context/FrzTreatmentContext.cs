using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzTreatment_P(DataTableRequest dt)
        {
            FrzTreatmentCE usr = dt.GetFilter<FrzTreatmentCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzTreatment_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("SplID", usr.SplID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzTreatmentCE> list = ObjContext.Translate<FrzTreatmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzTreatmentCE> FrzTreatment_L(FrzTreatmentCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzTreatment_L"
                //, SqlHelper.SqlParameter("FfsID", dt.FfsID)
                );

            List<FrzTreatmentCE> list = ObjContext.Translate<FrzTreatmentCE>(reader).ToList();

            return list;
        }//FrzTreatment_Inactivate


        public void FrzTreatment_Inactivate(FrzTreatmentCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzTreatment_Inactivate"
                , SqlHelper.SqlParameter("SplID", dt.SplID)
                , SqlHelper.SqlParameter("UsrUpdateID", dt.UsrUpdateID)
                );

        }


    }
}

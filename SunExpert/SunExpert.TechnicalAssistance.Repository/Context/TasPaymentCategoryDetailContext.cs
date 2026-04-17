using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasPaymentCategoryDetailbyPagination(DataTableRequest dt)
        {
            TasPaymentCategoryDetailCE usr = dt.GetFilter<TasPaymentCategoryDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPaymentCategoryDetailCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("CtgID", usr.CtgID)
            //, SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasPaymentCategoryDetailCE> list = ObjContext.Translate<TasPaymentCategoryDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }



        public List<TasPaymentCategoryDetailCE> TasPaymentCategoryDetail_List(int CtgID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasPaymentCategoryDetail_List",
                SqlHelper.SqlParameter("CtgID", CtgID)
                );


            List<TasPaymentCategoryDetailCE> list = ObjContext.Translate<TasPaymentCategoryDetailCE>(reader).ToList();

            return list;


        }



    }
}

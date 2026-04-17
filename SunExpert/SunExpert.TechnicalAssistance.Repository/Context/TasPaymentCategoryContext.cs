using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasPaymentCategorybyPagination(DataTableRequest dt)
        {
            TasPaymentCategoryCE usr = dt.GetFilter<TasPaymentCategoryCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPaymentControllerCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                , SqlHelper.SqlParameter("TypeShip", usr.TypeShip)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasPaymentCategoryCE> list = ObjContext.Translate<TasPaymentCategoryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public TasPaymentCategory TasPaymentCategoryByID(int CtgID)
        {          

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPaymentCategoryByID"
                , SqlHelper.SqlParameter("CtgID", CtgID)             
            );

            TasPaymentCategory list = ObjContext.Translate<TasPaymentCategory>(reader).FirstOrDefault(); ;
            
            return list;
        }
    }
}

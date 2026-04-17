using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasPlagueByPagination(DataTableRequest dt)
        {
            TasPlagueCE usr = dt.GetFilter<TasPlagueCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPlague_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("DedID", usr.DedID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasPlagueCE> list = ObjContext.Translate<TasPlagueCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasPlagueCE> TasPlagueList(TasPlagueCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasPlague_List"
                , SqlHelper.SqlParameter("PlDescription", obj.DedDescription)
                , SqlHelper.SqlParameter("TypeCultive", obj.DedID)
            );



            return ObjContext.Translate<TasPlagueCE>(reader).ToList();






        }
    }
}

using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Paginacion
        public DataTableAdapter GenPersonVisit_P(DataTableRequest dt)
        {
            GenPersonVisitFilter filter = dt.GetFilter<GenPersonVisitFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPersonVisit_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("PrvDocumentNumber", filter.PrvDocumentNumber)
                    , SqlHelper.SqlParameter("TypeCompany", filter.TypeCompany)
                    , SqlHelper.SqlParameter("PrvBeginDate", filter.PrvBeginDate)
                    , SqlHelper.SqlParameter("PrvEndDate", filter.PrvEndDate)

                );
            //
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPersonVisitCE> list = ObjContext.Translate<GenPersonVisitCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Visitas Por Fecha Y Documento
        public List<GenPersonVisitCE> GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "GenPersonVisit_ByDocAndDate"
                , SqlHelper.SqlParameter("PrvDocumentNumber", obj.PrvDocumentNumber)
                , SqlHelper.SqlParameter("PrvDateVisit", obj.PrvDateVisit)
            );

            var data = ObjContext.Translate<GenPersonVisitCE>(reader).ToList();

            return data;
        }
        #endregion

    }
}

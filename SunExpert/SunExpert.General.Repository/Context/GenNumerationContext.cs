using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenNumeration
        //public GenNumeration GenNumerationRecord(GenNumeration obj)
        //{
        //    return GenNumeration.FirstOrDefault(x => x.NumID == obj.NumID);
        //}
        public DataTableAdapter GenNumerationByPagination(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenNumerationCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenNumeration> list = ObjContext.Translate<GenNumeration>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region GenNumerationDocument
        public GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                  SqlHelper.SqlParameter("TypeDocument", obj.TypeDocument)
            };

            return SqlHelper.ExecuteSqlQuery<GenNumerationDocumentCE>(this, "GenNumerationDocument_Current", parameters).FirstOrDefault();
        }
        //public GenNumerationDocument GenNumerationDocumentRecord(GenNumerationDocument obj)
        //{
        //    return GenNumerationDocument.FirstOrDefault(x => x.NudID == obj.NudID);
        //}
        public DataTableAdapter GenNumerationDocumentByPagination(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenNumerationDocumentCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenNumerationDocumentCE> list = ObjContext.Translate<GenNumerationDocumentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        //public GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj)
        //{
        //    SqlParameter[] parameters = new SqlParameter[] {
        //          SqlHelper.SqlParameter("TypeDocument", obj.TypeDocument)
        //    };

        //    return SqlHelper.ExecuteSqlQuery<GenNumerationDocumentCE>(this, "GenNumerationDocument_Current", parameters).FirstOrDefault();
        //}
        #endregion
    }
}

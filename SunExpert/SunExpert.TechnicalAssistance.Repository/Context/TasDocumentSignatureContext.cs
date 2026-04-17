using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasDocumentSignature_P(DataTableRequest dt)
        {
            TasDocumentSignatureFilter filters = dt.GetFilter<TasDocumentSignatureFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasDocumentSignature_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("BeginDate", filters.BeginDate)
                , SqlHelper.SqlParameter("EndDate", filters.EndDate)
                , SqlHelper.SqlParameter("SignatureStatus", filters.SignatureStatus)
                , SqlHelper.SqlParameter("UsrCreateID", filters.UsrCreateID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasDocumentSignatureCE> list = ObjContext.Translate<TasDocumentSignatureCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasDocumentSignatureListMobileCE> TasDocumentSignatureListMobile(DataTableRequest dt)
        {
            TasDocumentSignatureFilter filters = dt.GetFilter<TasDocumentSignatureFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasDocumentSignatureList_Mobile"
                , SqlHelper.SqlParameter("PrsID", filters.PrsID)
                , SqlHelper.SqlParameter("BeginDate", filters.BeginDate)
                , SqlHelper.SqlParameter("EndDate", filters.EndDate)
                , SqlHelper.SqlParameter("SecStatus", filters.SecStatus)

            );
            List<TasDocumentSignatureListMobileCE> list = ObjContext.Translate<TasDocumentSignatureListMobileCE>(reader).ToList();
            return list;
        }

        public void TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile usr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasDocumentSignature_SaveMobile",
                    SqlHelper.SqlParameter("DtsID", usr.DtsID),
                    SqlHelper.SqlParameter("TypeDocumentSignature", usr.TypeDocumentSignature),
                    SqlHelper.SqlParameter("SignatureBase64", usr.SignatureBase64),
                    SqlHelper.SqlParameter("SignatureStatus", usr.SignatureStatus),
                    SqlHelper.SqlParameter("SignatureDate", usr.SignatureDate)
                );

                // Solo cerramos reader, no necesitamos leer datos
                reader.Close();
            }
            catch (SqlException ex)
            {
                // Captura el RAISERROR
                Console.WriteLine("Error del SP: " + ex.Message);
                throw;
            }
        }


        public void TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature usr)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasDocumentSignature_SaveElectronicSignature",
                    SqlHelper.SqlParameter("DtsID", usr.DtsID),
                    SqlHelper.SqlParameter("FileName", usr.FileNameNew)
                );

                // Solo cerramos reader, no necesitamos leer datos
                reader.Close();
            }
            catch (SqlException ex)
            {
                // Captura el RAISERROR
                Console.WriteLine("Error del SP: " + ex.Message);
                throw;
            }
        }


    }
}

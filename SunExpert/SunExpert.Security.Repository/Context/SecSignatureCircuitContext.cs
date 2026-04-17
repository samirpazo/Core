using SunExpert.Framework.Sql;
using SunExpert.Security.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        // Inserta UN documento para un circuito
        public void SecSignatureCircuit_AddDocument(int sciID, string originalName, string currentName, int order)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "SecSignatureCircuit_AddDocument",
                SqlHelper.SqlParameter("SciID", sciID),
                SqlHelper.SqlParameter("ScdOriginalName", originalName),
                SqlHelper.SqlParameter("ScdCurrentName", currentName),
                SqlHelper.SqlParameter("ScdOrder", order));
        }

        // Lista documentos de un circuito
        public List<SecSignatureCircuitDocumentCE> SecSignatureCircuitDocument_ListByCircuit(int sciID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SecSignatureCircuitDocument_ListByCircuit",
                SqlHelper.SqlParameter("SciID", sciID));

            var list = ObjContext.Translate<SecSignatureCircuitDocumentCE>(reader).ToList();
            return list;
        }

        // Obtiene un circuito completo por ID
        public SecSignatureCircuitCE SecSignatureCircuit_GetByID(int sciID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SecSignatureCircuit_GetByID",
                SqlHelper.SqlParameter("SciID", sciID));

            var list = ObjContext.Translate<SecSignatureCircuitCE>(reader).ToList();
            return list.FirstOrDefault();
        }

        // Obtiene un documento por ID
        public SecSignatureCircuitDocumentCE SecSignatureCircuitDocument_GetByID(int scdID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SecSignatureCircuitDocument_GetByID",
                SqlHelper.SqlParameter("ScdID", scdID));

            var list = ObjContext.Translate<SecSignatureCircuitDocumentCE>(reader).ToList();
            return list.FirstOrDefault();
        }

        public List<SecSignatureCircuitCE> SecSignatureCircuit_ListPending(int usrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SecSignatureCircuit_ListPending",
                SqlHelper.SqlParameter("UsrID", usrID));
            var list = ObjContext.Translate<SecSignatureCircuitCE>(reader).ToList();
            return list;
        }
        public void SecSignatureCircuit_UpdateStep(int sciID, int currentStep, int nextStep, int usrID, bool isComplete)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "SecSignatureCircuit_UpdateStep",
                SqlHelper.SqlParameter("SciID", sciID),
                SqlHelper.SqlParameter("CurrentStep", currentStep),
                SqlHelper.SqlParameter("NextStep", nextStep),
                SqlHelper.SqlParameter("UsrID", usrID),
                SqlHelper.SqlParameter("IsComplete", isComplete));

        }
        public void SecSignatureCircuitDocument_UpdateName(int scdID, string newName)
        {
            SqlHelper.ExecuteSqlCommand(this,
            "SecSignatureCircuitDocument_UpdateName",
            SqlHelper.SqlParameter("ScdID", scdID),
            SqlHelper.SqlParameter("NewName", newName));
        }
    }
}

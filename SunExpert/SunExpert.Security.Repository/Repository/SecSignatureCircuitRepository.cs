using SunExpert.Security.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Security.Repository
{
    public partial class SecurityRepository
    {
        // Implementación de SecSignatureCircuit_GetByID que faltaba
        public SecSignatureCircuitCE SecSignatureCircuit_GetByID(int sciID)
        {
            return _DbContext.SecSignatureCircuit_GetByID(sciID);
        }

        public List<SecSignatureCircuitCE> SecSignatureCircuit_ListPending(int usrID)
        {
            return _DbContext.SecSignatureCircuit_ListPending(usrID);
        }

        public void SecSignatureCircuit_UpdateStep(int sciID, int currentStep, int nextStep, int usrID, bool isComplete)
        {
            _DbContext.SecSignatureCircuit_UpdateStep(sciID, currentStep, nextStep, usrID, isComplete);
        }

        public void SecSignatureCircuitDocument_UpdateName(int scdID, string newName)
        {
            _DbContext.SecSignatureCircuitDocument_UpdateName(scdID, newName);
        }
        public void SecSignatureCircuit_AddDocuments(int sciID, List<SecSignatureCircuitDocumentCE> documents)
        {
            if (documents == null || documents.Count == 0)
                return;

            int order = 1;
            foreach (var doc in documents)
            {
                string original = doc.ScdOriginalName;
                string current = string.IsNullOrEmpty(doc.ScdCurrentName)
                    ? doc.ScdOriginalName
                    : doc.ScdCurrentName;

                _DbContext.SecSignatureCircuit_AddDocument(sciID, original, current, order);
                order++;
            }
        }

        // Lista documentos de un circuito
        public List<SecSignatureCircuitDocumentCE> SecSignatureCircuitDocument_ListByCircuit(int sciID)
        {
            return _DbContext.SecSignatureCircuitDocument_ListByCircuit(sciID);
        }

        public SecSignatureCircuitDocumentCE SecSignatureCircuitDocument_GetByID(int scdID)
        {
            return _DbContext.SecSignatureCircuitDocument_GetByID(scdID);
        }
    }
}

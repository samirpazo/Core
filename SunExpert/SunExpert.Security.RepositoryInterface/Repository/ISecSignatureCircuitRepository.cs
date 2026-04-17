using SunExpert.Security.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Security.RepositoryInterface
{
    public partial interface ISecurityRepository
    {
        SecSignatureCircuitCE SecSignatureCircuit_GetByID(int sciID);

        List<SecSignatureCircuitCE> SecSignatureCircuit_ListPending(int usrID);
        void SecSignatureCircuit_UpdateStep(int sciID, int currentStep, int nextStep, int usrID, bool isComplete);
        void SecSignatureCircuitDocument_UpdateName(int scdID, string newName);

        // NUEVOS MÉTODOS PARA CABECERA Y DOCUMENTOS DE CIRCUITO DE FIRMA
        //SecSignatureCircuitCE SecSignatureCircuit_InsertHeader(SecSignatureCircuitCE circuit);
        void SecSignatureCircuit_AddDocuments(int sciID, List<SecSignatureCircuitDocumentCE> documents);
        List<SecSignatureCircuitDocumentCE> SecSignatureCircuitDocument_ListByCircuit(int sciID);
        SecSignatureCircuitDocumentCE SecSignatureCircuitDocument_GetByID(int scdID);
    }
}

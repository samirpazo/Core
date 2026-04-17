using System;
using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        // Inserta solo la cabecera del circuito usando el SP SecSignatureCircuit_InsertHeader
        public SecSignatureCircuitCE SecSignatureCircuit_InsertHeader(SecSignatureCircuitCE circuit)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecSignatureCircuit_InsertHeader(circuit);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        // Agrega documentos a un circuito existente usando el SP SecSignatureCircuit_AddDocuments
        public void SecSignatureCircuit_AddDocuments(int sciID, List<SecSignatureCircuitDocumentCE> documents, int usrID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.SecSignatureCircuit_AddDocuments(sciID, documents, usrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        // Lista documentos de un circuito
        public List<SecSignatureCircuitDocumentCE> SecSignatureCircuitDocument_ListByCircuit(int sciID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecSignatureCircuitDocument_ListByCircuit(sciID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        // Obtiene un documento por ID
        public SecSignatureCircuitDocumentCE SecSignatureCircuitDocument_GetByID(int scdID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecSignatureCircuitDocument_GetByID(scdID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}

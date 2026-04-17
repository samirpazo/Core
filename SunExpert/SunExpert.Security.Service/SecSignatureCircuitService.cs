using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public SecSignatureCircuit SecSignatureCircuit_Insert(SecSignatureCircuitCE circuit, int usrCreate)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    // 1. Insertar Circuito
                    var entity = new SecSignatureCircuit
                    {
                        SciName = circuit.SciName,
                        SciCode = circuit.SciCode,
                        SciStatus = 1, // Pending
                        SciCurrentStep = 1,
                        UsrCreateID = usrCreate,
                        SciDate = DateTime.Now
                    };
                    
                    uow.Add(entity);
                    uow.SaveChangesTransaction();
                    
                    int sciID = entity.SciID;

                    // 2. Insertar Firmantes
                    if (circuit.Signers != null)
                    {
                        foreach (var signer in circuit.Signers)
                        {
                            var signerEntity = new SecSignatureCircuitSigner
                            {
                                SciID = sciID,
                                UsrID = signer.UsrID,
                                ScsOrder = signer.ScsOrder,
                                ScsStatus = 0 // Pending
                            };
                            uow.Add(signerEntity);
                        }
                    }

                    // 3. Insertar Documentos
                    if (circuit.Documents != null)
                    {
                        foreach (var doc in circuit.Documents)
                        {
                            var docEntity = new SecSignatureCircuitDocument
                            {
                                SciID = sciID,
                                ScdOriginalName = doc.ScdOriginalName,
                                ScdCurrentName = doc.ScdOriginalName, // Inicialmente igual
                                ScdOrder = doc.ScdID // Usamos ID temporal o orden si viene
                            };
                            uow.Add(docEntity);
                        }
                    }

                    uow.SaveChangesTransaction();
                    return entity;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public SecSignatureCircuitCE SecSignatureCircuit_GetByID(int sciID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    // Usamos el método específico del repositorio que ejecuta el SP y devuelve el objeto completo
                    return uow.SecurityRepository.SecSignatureCircuit_GetByID(sciID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<SecSignatureCircuitCE> SecSignatureCircuit_ListPending(int usrID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecSignatureCircuit_ListPending(usrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void SecSignatureCircuit_SignStep(int sciID, int usrID, List<SecSignatureCircuitDocumentCE> signedDocs)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    // 1. Obtener estado actual
                    var circuit = uow.SecurityRepository.SecSignatureCircuit_GetByID(sciID);
                    if (circuit == null) throw new Exception("Circuito no encontrado");

                    // Validar que sea el turno del usuario
                    var currentSigner = circuit.Signers.FirstOrDefault(s => s.ScsOrder == circuit.SciCurrentStep);
                    if (currentSigner == null || currentSigner.UsrID != usrID)
                        throw new Exception("No es el turno de este usuario o el circuito está en estado inválido.");

                    // 2. Actualizar nombres de documentos (versiones)
                    foreach (var doc in signedDocs)
                    {
                        uow.SecurityRepository.SecSignatureCircuitDocument_UpdateName(doc.ScdID, doc.ScdCurrentName);
                    }

                    // 3. Calcular siguiente paso
                    int nextStep = circuit.SciCurrentStep + 1;
                    bool isComplete = false;
                    
                    // Verificar si hay más firmantes
                    var nextSigner = circuit.Signers.FirstOrDefault(s => s.ScsOrder == nextStep);
                    if (nextSigner == null)
                    {
                        isComplete = true; // No hay más pasos, circuito completado
                    }

                    // 4. Actualizar estado del circuito y del firmante actual
                    uow.SecurityRepository.SecSignatureCircuit_UpdateStep(sciID, circuit.SciCurrentStep, nextStep, usrID, isComplete);

                    uow.SaveChangesTransaction(); // Aunque los métodos repo usan ADO directo, mantenemos el patrón
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public void SecSignatureCircuit_AddDocuments(int sciID, List<SecSignatureCircuitDocumentCE> documents)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SecurityRepository.SecSignatureCircuit_AddDocuments(sciID, documents);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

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

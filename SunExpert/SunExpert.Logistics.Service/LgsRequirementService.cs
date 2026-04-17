using Microsoft.AspNet.SignalR.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Security.Domain;
using SunExpert.Security.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using SAP = SAPbobsCOM;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {

        //private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        //private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        #region Obtener los bienes y servicios
        public List<LgsGoodServiceCE> LgsGoodService_List()
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsGoodService_List();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        public LgsRequirementCE Lgs_Requirement_ByID(LgsRequirementCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.Lgs_Requirement_ByID(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter LgsRequirement_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirement_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public DataTableAdapter LgsRequirement_PH(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirement_PH(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public DataTableAdapter LgsRequirement_Pending_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirement_Pending_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<SecApprovalCircuitCE> LgsRequirement_Save(LgsRequirement obj, int AccID)
        {
            DataTableAdapter list = new DataTableAdapter();
            List<SecApprovalCircuitCE> listC = new List<SecApprovalCircuitCE>();
            int PstParentID = 0;
            byte TypeApprovalValue = (byte)(obj.TypeRequirement == 1 ? 1 : 4);
            try
            {
                using (ILogisticsUoW uow = GetUoWInstance())
                {
                    //|| obj.ReqStatus == 3 || obj.ReqStatus == 4
                    if (obj.ReqStatus == 5)
                    {
                        //obj.ReqStatus = 5;
                        obj.SecStatus = 1; // SI ES BORRADOR
                    }
                    else
                    {
                        obj.SecStatus = 3; // ESTADO DE ESPERA POR CONFIRMACION DE CREACION
                    }
                    if (obj.ReqID != 0)
                    {
                        List<LgsRequirementDetail> details = obj.Details;
                        obj.Details = null;
                        uow.LogisticsRepository.Attach(obj);
                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].ReqID = obj.ReqID;
                                uow.LogisticsRepository.Attach(details[i]);
                            }
                        }
                    }
                    else
                    {
                        uow.LogisticsRepository.Add(obj);
                    }
                    uow.SaveChangesTransaction();
                }

                using (SecurityUoW uows = new SecurityUoW())
                {
                    if (AccID == 0 && obj.ReqStatus == 4 && obj.SecStatus == 3)
                        listC = uows.SecurityRepository.SecCircuit_ListByTrigger
                            (new SecApprovalTransactionCE { TypeApproval = TypeApprovalValue, UsrIDTrigger = obj.UsrCreateID, DocEntry = obj.ReqID });
                    if (listC.Count == 1) AccID = listC[0].AccID;
                    if (listC.Count > 1) { return listC; }

                    if (obj.ReqStatus == 4 && obj.SecStatus == 3)
                    {
                        if (listC.Count == 0 && AccID == 0)
                            uows.SecurityRepository.SecApprovalTransactionApproved //ACTUALIZA EL REQ A CREADO
                                   (new SecApprovalTransactionCE
                                   {
                                       TypeApproval = 1,
                                       DocEntry = obj.ReqID,
                                       AtsObservation = "",
                                       DocumentNumber = obj.ReqDocumentNumber,
                                       AtsStatus = 0,
                                       UsrIDTrigger = obj.UsrCreateID,
                                       UsrCreateID = obj.UsrCreateID,
                                       AccID = null,
                                       UsrUpdateID = obj.UsrUpdateID
                                   });
                        if (listC.Count == 1 || AccID != 0)
                            PstParentID = (int)uows.SecurityRepository.SecApprovalTransactionApproved
                                      (new SecApprovalTransactionCE
                                      {
                                          TypeApproval = 1,
                                          DocEntry = obj.ReqID,
                                          AtsObservation = "",
                                          DocumentNumber = obj.ReqDocumentNumber,
                                          AtsStatus = 0,
                                          UsrIDTrigger = obj.UsrCreateID,
                                          UsrCreateID = obj.UsrCreateID,
                                          AccID = AccID,
                                          UsrUpdateID = obj.UsrUpdateID,
                                      }).PstID;
                    }
                    return listC;
                }
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
            finally
            {
                if (obj.ReqStatus == 4 && PstParentID != 0)
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageGroup", new
                    {
                        Name = "Solicitud de Requerimiento",
                        Body = "Requerimiento:  " + obj.ReqDocumentNumber,
                        Link = "172.16.1.9:8182"
                    }, PstParentID);
                }
            }

        }
        public List<ConceptServiceCE> LgsServiceConcept_L()
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsServiceConcept_L();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable LgsRequirementDetail_R(LgsRequirementCE obj)
        {
            DataTable dt = new DataTable();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.LogisticsRepository.LgsRequirementDetail_R(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public List<ConceptServiceAccountCE> LgsAccountConcept_L(string ConName)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsAccountConcept_L(ConName);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        #region Verificar si el requerimiento esta cargado en salida de mercancia
        public int LgsRequirement_VerifyWareExit(LgsRequirementCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    int r = uow.LogisticsRepository.LgsRequirement_VerifyWareExit(obj);
                    return r;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

            }
        }
        #endregion

        #region CargaSAP
        public bool loadSAP(LgsRequirementCE obj, SecUserSAPCE userSAP)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    int itsCharge = 0;
                    itsCharge = this.LgsRequirement_VerifyWareExit(obj);
                    if (itsCharge > 0)
                    {
                        throw new Exception("El requerimiento ya esta cargado");
                    }
                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                    SAPHelper.Company.StartTransaction();

                    int lRetCode;
                    String sErrMsg;
                    int lErrCode;
                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
                    SAPbobsCOM.Documents oSalidaMercanciaSAP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oInventoryGenExit);

                    obj.ReqDate = DateTime.Now;
                    oSalidaMercanciaSAP.TaxDate = obj.ReqDate.Value;
                    oSalidaMercanciaSAP.DocDate = obj.ReqDate.Value;
                    oSalidaMercanciaSAP.Reference2 = obj.ReqID.ToString();
                    LgsInventoryExit exit = new LgsInventoryExit()
                    {
                        IexCommentary = obj.RequestComments,
                        IexDate = obj.ReqDate.Value,
                        IexGloss = obj.RequestAccount,
                        //      PrsDocumentNumberOutput = obj.RequestDispatchedSAP,
                        Details = new List<LgsInventoryExitDetail>()
                    };
                    LgsInventoryExitDetail det;//= new LgsInventoryExitDetailCE();
                    foreach (var objtemp in obj.Detail)
                    {
                        det = new LgsInventoryExitDetail()
                        {
                            ArtCode = objtemp.ArtCode,
                            BslID = objtemp.BslID,
                            CceID = objtemp.CceID,
                            ComID = objtemp.ComID,
                            DerDocumentNumber = obj.ReqDocumentNumber,
                            DerNumLine = (int)objtemp.DerNumLine,
                            IedDescription = objtemp.DerDescription,
                            IedQuantity = objtemp.DerQuantityServed,
                            PrjCode = objtemp.PrjCode,
                            TypeCost = objtemp.TypeCost,
                            TypeMaintenance = objtemp.TypeMaintenance,
                            WhsID = 1,// Convert.ToInt32( objtemp.WhsID),
                            SitID = objtemp.SitID,
                            SisID = objtemp.SisID

                        };

                        exit.Details.Add(det);
                        oSalidaMercanciaSAP.Lines.ItemCode = objtemp.ArtCode;
                        oSalidaMercanciaSAP.Lines.WarehouseCode = "01";// objtemp.WhsID;
                        oSalidaMercanciaSAP.Lines.Quantity = (double)objtemp.DerQuantityServed;
                        oSalidaMercanciaSAP.Lines.CostingCode = objtemp.CceID.ToString();
                        oSalidaMercanciaSAP.Lines.CostingCode2 = objtemp.BslID.ToString();
                        oSalidaMercanciaSAP.Lines.CostingCode3 = objtemp.TypeCostName;
                        oSalidaMercanciaSAP.Lines.ProjectCode = objtemp.PrjCode;
                        //oSalidaMercanciaSAP.Lines.AccountCode = objtemp.ac;                        
                        oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_NOMPROY").Value = objtemp.PrjName;
                        oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SYP_REQUERIMIENTO").Value = obj.ReqDocumentNumber;
                        oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_REQLINEA").Value = objtemp.DerNumLine.ToString();
                        //    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_MTO_UBICACION").Value = objtemp.SitID.ToString() ?? "";
                        //    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_MTO_SISTEMA").Value = objtemp.SisID.ToString() ?? "";
                        //   oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_MTO_COMPONENTE").Value = objtemp.ComID.ToString() ?? "";
                        oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_REQID").Value = obj.ReqID.ToString() ?? "";

                        oSalidaMercanciaSAP.Lines.Add();

                    }

                    oSalidaMercanciaSAP.Comments = obj.RequestRegisteredSAP;
                    oSalidaMercanciaSAP.JournalMemo = obj.RequestAccount;
                    oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_RECOGIDO").Value = obj.RequestCollectedSAP;
                    oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_AUTORIZADO").Value = obj.RequestDispatchedSAP;
                    oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_COMENTARIOS").Value = obj.RequestComments;
                    //Crear campo en SAP
                    oSalidaMercanciaSAP.UserFields.Fields.Item("U_SUN_REQID").Value = obj.ReqID.ToString() ?? "";

                    lRetCode = oSalidaMercanciaSAP.Add();

                    if (lRetCode != 0)
                    {
                        SAPHelper.Company.GetLastError(out lErrCode, out sErrMsg);
                        throw new Exception(sErrMsg);
                    }
                    else
                    {
                        int OutSalidaMercancianSAP = Convert.ToInt32(SAPHelper.Company.GetNewObjectKey());
                        exit.IexCodeExternal = OutSalidaMercancianSAP.ToString();
                        exit.NtpDispatchedID = (int)obj.NtpDispatchedID;
                        exit.NtpCollectedID = (int)obj.NtpCollectedID;
                        uow.LogisticsRepository.Add<LgsInventoryExit>(exit);
                        uow.SaveChanges();

                    }
                    SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    SAPHelper.Company.Disconnect();
                    //SAPHelper.CloseConection();
                    uow.Commit();

                    return true;

                }
                catch (Exception ex)
                {
                    //uow.Rollback();
                    //  if (SAPHelper.Company.InTransaction)
                    //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_RollBack);

                    SAPHelper.CloseConection();
                    throw ex;
                    //return false;
                }
                finally
                {
                    SAPHelper.CloseConection();
                }

            }
        }

        public async Task<bool> loadsapoutbound_api(LgsRequirementCE obj, SecUserSAPCE userSAP)
        {
            string sessionID = "";
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    int itsCharge = 0;
                    itsCharge = this.LgsRequirement_VerifyWareExit(obj);
                    if (itsCharge > 0)
                    {
                        throw new Exception("El requerimiento ya esta cargado");
                    }

                    var objLogin = new
                    {
                        CompanyDB = SAP_COMPANY,
                        UserName = userSAP.UssUserCode,
                        Password = Encrypter.Decrypt(userSAP.UssPassword)
                    };

                    var jsonContent_login = new StringContent(JsonConvert.SerializeObject(objLogin), Encoding.UTF8, "application/json");


                    using (var client_sap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {

                        var loginResponse = await client_sap.PostAsync($"{SAP_SERVER}/Login/Login", jsonContent_login);
                        if (!loginResponse.IsSuccessStatusCode)
                        {
                            string error = await loginResponse.Content.ReadAsStringAsync();
                            throw new Exception("Error en la respuesta del login: " + error);
                        }
                        sessionID = await loginResponse.Content.ReadAsStringAsync();
                    }

                    dynamic oSalidaMercanciaSAP = new System.Dynamic.ExpandoObject();

                    obj.ReqDate = DateTime.Now;
                    oSalidaMercanciaSAP.TaxDate = obj.ReqDate.Value;
                    oSalidaMercanciaSAP.DocDate = obj.ReqDate.Value;
                    oSalidaMercanciaSAP.Reference2 = obj.ReqID.ToString();
                    LgsInventoryExit exit = new LgsInventoryExit()
                    {
                        IexCommentary = obj.RequestComments,
                        IexDate = obj.ReqDate.Value,
                        IexGloss = obj.RequestAccount,
                        //      PrsDocumentNumberOutput = obj.RequestDispatchedSAP,
                        Details = new List<LgsInventoryExitDetail>()
                    };
                    LgsInventoryExitDetail det;//= new LgsInventoryExitDetailCE();

                    var DocumentLines = new List<dynamic>();

                    foreach (var objtemp in obj.Detail)
                    {
                        dynamic DocumentLine = new System.Dynamic.ExpandoObject();

                        det = new LgsInventoryExitDetail()
                        {
                            ArtCode = objtemp.ArtCode,
                            BslID = objtemp.BslID,
                            CceID = objtemp.CceID,
                            ComID = objtemp.ComID,
                            DerDocumentNumber = obj.ReqDocumentNumber,
                            DerNumLine = (int)objtemp.DerNumLine,
                            IedDescription = objtemp.DerDescription,
                            IedQuantity = objtemp.DerQuantityServed,
                            PrjCode = objtemp.PrjCode,
                            TypeCost = objtemp.TypeCost,
                            TypeMaintenance = objtemp.TypeMaintenance,
                            WhsID = 1,// Convert.ToInt32( objtemp.WhsID),
                            SitID = objtemp.SitID,
                            SisID = objtemp.SisID

                        };

                        exit.Details.Add(det);
                        DocumentLine.ItemCode = objtemp.ArtCode;
                        DocumentLine.WarehouseCode = "01";// objtemp.WhsID;
                        DocumentLine.Quantity = (double)objtemp.DerQuantityServed;
                        DocumentLine.CostingCode = objtemp.CceID.ToString();
                        DocumentLine.CostingCode2 = objtemp.BslID.ToString();
                        DocumentLine.CostingCode3 = objtemp.TypeCostName;
                        DocumentLine.ProjectCode = objtemp.PrjCode;

                        DocumentLine.U_SUN_NOMPROY = objtemp.PrjName;
                        DocumentLine.U_SYP_REQUERIMIENTO = obj.ReqDocumentNumber;
                        DocumentLine.U_SUN_REQLINEA = objtemp.DerNumLine.ToString();

                        DocumentLine.U_SUN_REQID = obj.ReqID.ToString() ?? "";

                        //DocumentLine.Lines.Add();

                        DocumentLines.Add(DocumentLine);

                    }

                    oSalidaMercanciaSAP.Comments = obj.RequestRegisteredSAP;
                    oSalidaMercanciaSAP.JournalMemo = obj.RequestAccount;
                    oSalidaMercanciaSAP.U_SYP_RECOGIDO = obj.RequestCollectedSAP;
                    oSalidaMercanciaSAP.U_SYP_AUTORIZADO = obj.RequestDispatchedSAP;
                    oSalidaMercanciaSAP.U_SYP_COMENTARIOS = obj.RequestComments;
                    
                    oSalidaMercanciaSAP.U_SUN_REQID = obj.ReqID.ToString() ?? "";

                    oSalidaMercanciaSAP.DocumentLines = DocumentLines;

                    string Url = $"{SAP_SERVER}/InventoryGenExits/InventoryGenExits?sessionID={sessionID}";

                    using (var handler = new HttpClientHandler())
                    {
                        handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                        using (HttpClient client_sap = new HttpClient(handler))
                        {
                            client_sap.DefaultRequestHeaders.Add("Accept", "application/json");
                            var jsonContent = JsonConvert.SerializeObject(oSalidaMercanciaSAP, Formatting.Indented);
                            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client_sap.PostAsync(Url, content);
                            string responseData = await response.Content.ReadAsStringAsync();
                            if (response.IsSuccessStatusCode)
                            {
                                string unescapedJson = JsonConvert.DeserializeObject<string>(responseData);
                                JObject jsonObj = JObject.Parse(unescapedJson);
                                int DocEntry = jsonObj["DocEntry"].Value<int>();

                                exit.IexCodeExternal = DocEntry.ToString();
                                exit.NtpDispatchedID = (int)obj.NtpDispatchedID;
                                exit.NtpCollectedID = (int)obj.NtpCollectedID;
                                uow.LogisticsRepository.Add<LgsInventoryExit>(exit);
                                uow.SaveChanges();

                                foreach (var objtemp in obj.Detail)
                                {
                                    // Si recibimos una lista de precintos en el detalle, guardar uno por uno
                                    if (objtemp.SealCodes != null && objtemp.SealCodes.Count > 0)
                                    {
                                        foreach (var code in objtemp.SealCodes)
                                        {
                                            var sealCode = (code ?? "").Trim();
                                            if (sealCode.Length == 0) continue;

                                            var detailSaved = exit.Details.FirstOrDefault(d =>
                                                d.DerNumLine == objtemp.DerNumLine &&
                                                d.ArtCode == objtemp.ArtCode);

                                            if (detailSaved != null)
                                            {
                                                var seal = new LgsExitSeals()
                                                {
                                                    DerID = objtemp.DerID,
                                                    ReqID = obj.ReqID,
                                                    SlsCodeSeal = sealCode,
                                                    DerNumLine = (int)objtemp.DerNumLine,
                                                    ArtCode = objtemp.ArtCode,
                                                    SecStatus = 1,
                                                    UsrCreateID = obj.UsrCreateID ?? 0
                                                };

                                                uow.LogisticsRepository.Add<LgsExitSeals>(seal);
                                            }
                                        }
                                    }
                                }

                                // Guardar todos los precintos
                                uow.SaveChanges();
                            }
                            else
                            {
                                //var errorObj = JsonConvert.DeserializeObject<dynamic>(responseData);
                                throw new Exception(responseData);

                            }
                        }
                    }

                    //lRetCode = oSalidaMercanciaSAP.Add();

                    //if (lRetCode != 0)
                    //{
                    //    SAPHelper.Company.GetLastError(out lErrCode, out sErrMsg);
                    //    throw new Exception(sErrMsg);
                    //}
                    //else
                    //{
                    //    int OutSalidaMercancianSAP = Convert.ToInt32(SAPHelper.Company.GetNewObjectKey());
                    //    exit.IexCodeExternal = OutSalidaMercancianSAP.ToString();
                    //    exit.NtpDispatchedID = (int)obj.NtpDispatchedID;
                    //    exit.NtpCollectedID = (int)obj.NtpCollectedID;
                    //    uow.LogisticsRepository.Add<LgsInventoryExit>(exit);
                    //    uow.SaveChanges();

                    //}
                    //SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    //SAPHelper.Company.Disconnect();
                    //SAPHelper.CloseConection();
                    uow.Commit();

                    return true;

                }
                catch (Exception ex)
                {
                    throw ex;
                }
                //finally
                //{
                //    using (var client_sap = new HttpClient(new HttpClientHandler
                //    {
                //        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                //    }))
                //    {
                //        string apiUrl = $"{SAP_SERVER}/Logout/Logout?sessionID={sessionID}";
                //        var response3 = await client_sap.PostAsync(apiUrl, new StringContent(""));
                //        string json3 = await response3.Content.ReadAsStringAsync();
                //    }
                //}
            }
        }

        #endregion
        public DataTable LgsRequirementCEReportReceive(LgsRequirementCE obj)
        {
            DataTable dt = new DataTable();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.LogisticsRepository.LgsRequirementCEReportReceive(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dt;
        }


        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        public LgsRequirementDetailCE LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirement_ValidateQuantityByPurchase(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        public List<LgsRequirementBlockCE> LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirement_RequirementPurchaseByUser(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        public List<LgsExitSealsCE> Lgs_Requirement_SealCodeByDerID(int? DerID)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.Lgs_Requirement_SealCodeByDerID(DerID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}

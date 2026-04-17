using Microsoft.AspNet.SignalR.Client;
using Newtonsoft.Json;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SAP = SAPbobsCOM;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        public void LgsOrderPurchase_SetStatus(LgsOrderPurchaseCE ord)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.Lgs_OrderPurchase_SetStatus(ord);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<SecApprovalCircuitCE> LgsOrderPurcharse_Save(ref LgsOrderPurchase obj, int AccID, int requestID)
        {
            List<SecApprovalCircuitCE> listC = new List<SecApprovalCircuitCE>();
            SecAlertCE alert = null;
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    //if (obj.SecStatus == 0 && (obj.OrdID != null || obj.OrdID != 0))
                    //{
                    //    uow.LogisticsRepository.Attach<LgsOrderPurchase>(obj);
                    //    uow.SaveChangesTransaction();
                    //    return listC;
                    //}


                    List<LgsOrderPurchaseDetail> list = obj.Detail;
                    //obj.Detail = null;

                    //uow.SaveChangesTransaction();
                    var count = 0;
                    var sumSubTotal = 0m;
                    foreach (var x in list)
                    {
                        //suma de subtotales para comparar con el total
                        sumSubTotal += x.OddAmount.Value;

                        ////CODIGO PARA VALIDACION QUE NO SE REPITAN UN DETALLE DE UNA OC DAVID 
                        foreach (var y in list)
                        {
                            if (x.CceID == y.CceID && x.ArtCode == y.ArtCode && x.BslID == y.BslID && x.OddStatus == 1 && y.OddStatus == 1 && x.OddDescription == y.OddDescription)
                            {
                                count++;
                            }
                        }
                        if (count > 1)
                        {
                            //throw new Exception("No se puede agregar dos detalles iguales");

                        }
                        count = 0;
                    }


                    //if (sumSubTotal != obj.OrdTotal)
                    //{
                    //throw new Exception("La suma de subtotales de los detalles no es igual al Total");
                    //}

                    if (obj.OrdID == null || obj.OrdID == 0)
                    {
                        uow.LogisticsRepository.Add<LgsOrderPurchase>(obj);
                    }
                    else
                    {
                        obj.Detail = null;

                        uow.LogisticsRepository.Attach<LgsOrderPurchase>(obj);
                        foreach (var x in list)
                        {

                            x.OrdID = obj.OrdID;
                            if (x.OddID == 0 || x.OddID == null) uow.LogisticsRepository.Add(x);
                            else uow.LogisticsRepository.Attach(x);
                        }

                    }

                    uow.SaveChangesTransaction();

                    if (obj.OrdStatus == 7)
                    {
                        return listC;
                    }

                    if ((AccID == 0 && obj.OrdStatus == 0) || (obj.OrdStatus == 3 && AccID == 0))
                        using (SecurityUoW uows = new SecurityUoW())
                        {
                            listC = uows.SecurityRepository.SecCircuit_ListByTrigger
                                  (new SecApprovalTransactionCE { TypeApproval = 2, UsrIDTrigger = obj.UsrCreateID, DocEntry = (int)obj.OrdID });
                            if (listC.Count == 1) AccID = listC[0].AccID;
                        }
                    if (listC.Count > 1) { return listC; }
                    if (obj.OrdStatus == 0 || obj.OrdStatus == 3 || obj.OrdStatus == 4)
                        using (SecurityUoW uowser = new SecurityUoW())
                        {
                            if (listC.Count == 0 && AccID == 0) uowser.SecurityRepository.SecApprovalTransactionApproved
                                       (new SecApprovalTransactionCE
                                       {
                                           TypeApproval = 2,
                                           DocEntry = (int)obj.OrdID,
                                           AtsObservation = "",
                                           DocumentNumber = obj.OrdDocumentNumber,
                                           AtsStatus = 0,
                                           UsrIDTrigger = obj.UsrCreateID,
                                           UsrCreateID = obj.UsrCreateID,
                                           AccID = null,
                                           UsrUpdateID = obj.UsrUpdateID
                                       });
                            if (listC.Count == 1 || AccID != 0)
                                alert = uowser.SecurityRepository.SecApprovalTransactionApproved
                                      (new SecApprovalTransactionCE
                                      {
                                          TypeApproval = 2,
                                          DocEntry = (int)obj.OrdID,
                                          AtsObservation = "",
                                          DocumentNumber = obj.OrdDocumentNumber,
                                          AtsStatus = 0,
                                          UsrIDTrigger = obj.UsrCreateID,
                                          UsrCreateID = obj.UsrCreateID,
                                          UsrUpdateID = obj.UsrUpdateID,
                                          AccID = AccID
                                      });
                        }
                    return listC;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                finally
                {
                    if (alert != null)
                        if ((int)alert.PstID != 0)
                        {
                            var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                            var hub = connection.CreateHubProxy("notification");
                            connection.Start().Wait();
                            hub.Invoke("SendMessageGroup", new
                            {
                                Name = "Solicitud Orden de Compra",
                                Body = "Requerimiento:  " + obj.OrdDocumentNumber,
                                Link = "172.16.1.135:8080"//"172.16.1.9:8182"
                            }, (int)alert.PstID);
                        }
                }
            }
        }
        public DataTable LgsOrderPurchasePDF(LgsOrderPurchaseCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchasePDF(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable LgsOrderPurchaseReport(LgsOrderPurchaseCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchaseReport(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public async Task<DataTableAdapter> LgsOrderPurchase_P(DataTableRequest dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return await uow.LogisticsRepository.LgsOrderPurchase_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTableAdapter LgsOrderPurchase_Pending_P(DataTableRequest dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchase_Pending_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<LgsOrderPurchase_LW> LgsOrderPurchase_LW(int UsrID, int requestID)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchase_LW(UsrID, requestID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTableAdapter LgsOrderPurchase_ApprovalList(DataTableRequest dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchase_ApprovalList(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        #region CargaSAP
        public bool LoadOrderPurcharseSAP(LgsOrderPurchaseCE obj, SecUserSAPCE userSAP, string urlAttach)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();
                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                    //  SAPHelper.Company.StartTransaction();

                    int lRetCode;
                    String sErrMsg;
                    int lErrCode;
                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
                    SAPbobsCOM.Documents oOrdendeCompraSAP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oPurchaseOrders);
                    oOrdendeCompraSAP.DocObjectCode = SAP.BoObjectTypes.oPurchaseOrders;
                    if (obj.TypeOrder == 1)
                        oOrdendeCompraSAP.DocType = SAP.BoDocumentTypes.dDocument_Items;
                    else
                        oOrdendeCompraSAP.DocType = SAP.BoDocumentTypes.dDocument_Service;
                    int serie = 0;
                    int correlative = 0;
                    string period = "";

                    DateTime periodDate = (DateTime)obj.OrdDate;

                    period = periodDate.ToString("yyyy-MM");
                    oRecordset.DoQuery("Select MAX(Series) from NNM1 WHERE SeriesName like 'OCP%' AND Indicator='" + period + "'");
                    serie = oRecordset.Fields.Item(0).Value;
                    oRecordset.DoQuery("Select NextNumber from NNM1 WHERE Series = " + serie.ToString());
                    correlative = oRecordset.Fields.Item(0).Value;
                    oOrdendeCompraSAP.Series = serie;
                    oOrdendeCompraSAP.DocNum = correlative;

                    //agregamos el campo de bienes y servicios para cargar a sap
                    if (obj.OrdGoodService == null)
                    {
                        oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_BIESRVADQ").Value = "*";
                    }
                    else
                    {
                        oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_BIESRVADQ").Value = obj.OrdGoodService.ToString();
                    }


                    oOrdendeCompraSAP.CardCode = obj.SupCode;
                    oOrdendeCompraSAP.CardName = obj.SupName;
                    if (obj.ConID != null)
                        oOrdendeCompraSAP.ContactPersonCode = (int)obj.ConID;
                    oOrdendeCompraSAP.DocCurrency = obj.Detail[0].TypeCurrencyName;
                    oOrdendeCompraSAP.DocRate = (double)obj.OrdExchangeRateCurrency;
                    oOrdendeCompraSAP.TaxDate = periodDate;
                    //verificar que cuando este cerrado el periodo ya no sera la misma fecha de la orden, debe permitir editar antes de subir
                    oOrdendeCompraSAP.DocDueDate = periodDate;
                    oOrdendeCompraSAP.DocDate = periodDate;

                    //GRUPO DE CONDICION DE PAGO ENTERO
                    //  oOrdendeCompraSAP.GroupNumber = 204;
                    oOrdendeCompraSAP.PaymentGroupCode = (int)obj.PytID;
                    //oOrdendeCompraSAP.AuthorizationStatus = DocumentAuthorizationStatusEnum.dasApproved;
                    //oOrdendeCompraSAP.AuthorizationCode = "P";



                    foreach (var objtemp in obj.Detail)
                    {
                        if (obj.TypeOrder == 1) oOrdendeCompraSAP.Lines.ItemCode = objtemp.ArtCode;
                        oOrdendeCompraSAP.Lines.ItemDescription = objtemp.OddDescription;
                        if (obj.TypeOrder == 1) oOrdendeCompraSAP.Lines.Quantity = (double)objtemp.OddQuantity;
                        if (obj.TypeOrder == 3)
                        {
                            oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_CANTSER").Value = 1;
                            oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_UNMED").Value = "SERV";
                        }
                        oOrdendeCompraSAP.Lines.UnitPrice = (double)objtemp.OddUnitPrice;
                        //descuento
                        oOrdendeCompraSAP.Lines.DiscountPercent = 0;

                        if (obj.TypeOrder == 1) oOrdendeCompraSAP.Lines.MeasureUnit = objtemp.OddMeasureUnit;
                        oOrdendeCompraSAP.Lines.TaxCode = objtemp.TaxCode;
                        oOrdendeCompraSAP.Lines.TaxPercentagePerRow = (double)objtemp.OddTaxPercentage;
                        oOrdendeCompraSAP.Lines.TaxTotal = (double)objtemp.OddTaxAmount;
                        oOrdendeCompraSAP.Lines.ShipDate = (DateTime)obj.OrdDate;

                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_FECHAR").Value = obj.OrdDate;
                        if (objtemp.ReqID != null) oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SUN_REQID").Value = objtemp.ReqID;
                        oOrdendeCompraSAP.Lines.AccountCode = objtemp.OddAccount;
                        oOrdendeCompraSAP.Lines.Currency = objtemp.TypeCurrencyName;

                        oOrdendeCompraSAP.Lines.Rate = (double)obj.OrdExchangeRateCurrency;
                        oOrdendeCompraSAP.Lines.CostingCode = objtemp.CceID.ToString();
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMCC").Value = objtemp.CceName;
                        oOrdendeCompraSAP.Lines.CostingCode2 = objtemp.BslID.ToString();
                        oOrdendeCompraSAP.Lines.CostingCode3 = objtemp.TypeCostName.ToString();
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMLN").Value = objtemp.BslName;
                        oOrdendeCompraSAP.Lines.ProjectCode = objtemp.PrjCode;

                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SUN_NOMPROY").Value = objtemp.PrjName;
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMTIPO").Value = objtemp.TypeCostName;
                        if (objtemp.OddObservation != null) oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_REQCOMENTARIO").Value = objtemp.OddObservation;
                        if (objtemp.DerNumLine != null) oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SUN_REQLINEA").Value = objtemp.DerNumLine.ToString();

                        oOrdendeCompraSAP.Lines.Add();
                    }
                    oOrdendeCompraSAP.SalesPersonCode = (int)obj.OfficePurchase;
                    //   oOrdendeCompraSAP.DocumentsOwner = userSAP.UsrID;
                    oOrdendeCompraSAP.Comments = obj.OrdObservation;
                    //   oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_AREA").Value = obj.AreID;
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_CAMPANA").Value = obj.CmpName;
                    if (obj.QuoteNumber != null)
                        oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_NCOTI").Value = obj.QuoteNumber;
                    // oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_AREASOL").Value = obj.AreIDRequest;
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_OP").Value = obj.TypePurchaseName;
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_TCOMPRA").Value = obj.ClassOperationPurchaseName;

                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_COMENTARIOS").Value = obj.OrdObservation == null ? "" : obj.OrdObservation;
                    if (obj.OrdAttach1 != null && obj.OrdAttach1 != "") oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_ANEXO1").Value = @urlAttach + @"\" + obj.OrdAttach1;
                    if (obj.OrdAttach2 != null && obj.OrdAttach2 != "") oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_ANEXO2").Value = @urlAttach + @"\" + obj.OrdAttach2;
                    if (obj.OrdAttach3 != null && obj.OrdAttach3 != "") oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_ANEXO3").Value = @urlAttach + @"\" + obj.OrdAttach3;
                    if (obj.OrdAttach4 != null && obj.OrdAttach4 != "") oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_ANEXO4").Value = @urlAttach + @"\" + obj.OrdAttach4;

                    //oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_CHECKING").Value = Me.cbChecking.SelectedValue
                    //Crear campo en SAP
                    if (obj.OrdID != null) oOrdendeCompraSAP.UserFields.Fields.Item("U_SUN_REQID").Value = obj.OrdID;

                    lRetCode = oOrdendeCompraSAP.Add();

                    if (lRetCode != 0)
                    {
                        SAPHelper.Company.GetLastError(out lErrCode, out sErrMsg);
                        throw new Exception(sErrMsg);
                    }
                    else
                    {
                        //oRecordset.DoQuery("SELECT DocEntry FROM OPOR WHERE U_SUN_REQID ='" + obj.OrdID + "'");
                        int OutOrdenCompraSAP = Convert.ToInt32(SAPHelper.Company.GetNewObjectKey());//oRecordset.Fields.Item(0).Value;//
                        LgsOrderPurchase order = new LgsOrderPurchase();
                        order.DocNumOutput = OutOrdenCompraSAP.ToString();
                        order.OrdStatus = (byte)5;
                        obj.DocNumOutput = OutOrdenCompraSAP.ToString();
                        order.OrdDocNum = oOrdendeCompraSAP.DocNum;
                        obj.OrdStatus = (byte)5;
                        order.OrdID = obj.OrdID;
                        order.OrdAttach1 = obj.OrdAttach1;
                        order.OrdAttach2 = obj.OrdAttach2;
                        order.OrdAttach3 = obj.OrdAttach3;
                        order.OrdAttach4 = obj.OrdAttach4;
                        order.CmpID = obj.CmpID;
                        order.ConID = obj.ConID;
                        order.DateInput = obj.DateInput;
                        order.DateOutput = obj.DateOutput;
                        order.DocNumInput = obj.DocNumInput;
                        order.ManagerPurchase = obj.ManagerPurchase;
                        order.OfficePurchase = obj.OfficePurchase;
                        order.ClassOperationPurchase = obj.ClassOperationPurchase;
                        order.PytID = obj.PytID;
                        order.OrdCardCode = obj.OrdCardCode;
                        order.OrdCardName = obj.OrdCardName;
                        order.OrdCompra = obj.OrdCompra;
                        order.OrdConti = obj.OrdConti;
                        order.OrdDate = obj.OrdDate;
                        order.OrdDiscountPercentage = obj.OrdDiscountPercentage == null ? 0 : obj.OrdDiscountPercentage;
                        order.OrdDiscuont = obj.OrdDiscuont == null ? 0 : obj.OrdDiscuont;
                        order.OrdDocCur = obj.OrdDocCur;
                        order.OrdDocNum = obj.OrdDocNum;
                        order.OrdDocRate = obj.OrdDocRate == null ? 0 : obj.OrdDocRate;
                        order.OrdDocumentNumber = obj.OrdDocumentNumber;
                        order.OrdExchangeRateCurrency = obj.OrdExchangeRateCurrency == null ? 0 : obj.OrdExchangeRateCurrency;
                        order.OrdObservation = obj.OrdObservation;
                        order.OrdOp = obj.OrdOp;
                        order.OrdSeries = obj.OrdSeries;
                        order.OrdSubTotal = obj.OrdSubTotal == null ? 0 : obj.OrdSubTotal;
                        order.OrdTaxAmount = obj.OrdTaxAmount == null ? 0 : obj.OrdTaxAmount;
                        order.OrdTotal = obj.OrdTotal;
                        order.QuoteNumber = obj.QuoteNumber;
                        order.SecStatus = obj.SecStatus;
                        order.SupCode = obj.SupCode;
                        order.TypeCurrency = obj.TypeCurrency;
                        order.TypeObject = obj.TypeObject;
                        order.TypeOrder = obj.TypeOrder;
                        order.TypePurchase = obj.TypePurchase;
                        order.UsrUpdateID = obj.UsrUpdateID;
                        uow.LogisticsRepository.Attach<LgsOrderPurchase>(order);
                        //uow.LogisticsRepository.Lgs_OrderPurchase_SetStatus(obj);
                        uow.SaveChanges();


                        //uow.SaveChangesTransaction();
                    }
                    //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_Commit);
                    SAPHelper.CloseConection();
                    uow.Commit();
                    uow.LogisticsRepository.Lgs_OrderPurchase_SetStatus(obj);
                    return true;

                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    //if (SAPHelper.Company.InTransaction)
                    //   SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_RollBack);

                    SAPHelper.CloseConection();
                    throw ex;
                }
            }
        }

        public async Task<bool> LoadOrderPurcharseSAPDemo(LgsOrderPurchaseCE obj, SecUserSAPCE userSAP, string urlAttach)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                userSAP.UssUserCode,
                Encrypter.Decrypt(userSAP.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    //int lRetCode;

                    //SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
                    //SAPbobsCOM.Documents oOrdendeCompraSAP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oPurchaseOrders);

                    dynamic oOrdendeCompraSAP = new ExpandoObject();
                    oOrdendeCompraSAP.DocumentLines = new List<dynamic>();

                    oOrdendeCompraSAP.DocObjectCode = "oPurchaseOrders";
                    if (obj.TypeOrder == 1)
                        oOrdendeCompraSAP.DocType = "dDocument_Items";
                    else
                        oOrdendeCompraSAP.DocType = "dDocument_Service";

                    //int serie = 0;
                    //int correlative = 0;
                    //string period = "";

                    DateTime periodDate = (DateTime)obj.OrdDate;

                    //period = periodDate.ToString("yyyy-MM");
                    //oRecordset.DoQuery("Select MAX(Series) from NNM1 WHERE SeriesName like 'OCP%' AND Indicator='" + period + "'");
                    //serie = oRecordset.Fields.Item(0).Value;
                    //oRecordset.DoQuery("Select NextNumber from NNM1 WHERE Series = " + serie.ToString());
                    //correlative = oRecordset.Fields.Item(0).Value;
                    //oOrdendeCompraSAP.Series = serie;
                    //oOrdendeCompraSAP.DocNum = correlative;

                    //agregamos el campo de bienes y servicios para cargar a sap
                    if (obj.OrdGoodService == null)
                    {
                        oOrdendeCompraSAP.U_SYP_BIESRVADQ = "*";
                    }
                    else
                    {
                        oOrdendeCompraSAP.U_SYP_BIESRVADQ = obj.OrdGoodService.ToString();
                    }


                    oOrdendeCompraSAP.CardCode = obj.SupCode;
                    oOrdendeCompraSAP.CardName = obj.SupName;
                    if (obj.ConID != null)
                        oOrdendeCompraSAP.ContactPersonCode = (int)obj.ConID;
                    oOrdendeCompraSAP.DocCurrency = obj.Detail[0].TypeCurrencyName;
                    oOrdendeCompraSAP.DocRate = (double)obj.OrdExchangeRateCurrency;
                    oOrdendeCompraSAP.TaxDate = periodDate;
                    //verificar que cuando este cerrado el periodo ya no sera la misma fecha de la orden, debe permitir editar antes de subir
                    oOrdendeCompraSAP.DocDueDate = periodDate;
                    oOrdendeCompraSAP.DocDate = periodDate;

                    //GRUPO DE CONDICION DE PAGO ENTERO
                    oOrdendeCompraSAP.PaymentGroupCode = (int)obj.PytID;

                    foreach (var objtemp in obj.Detail)
                    {
                        dynamic linea = new ExpandoObject();

                        if (obj.TypeOrder == 1) linea.ItemCode = objtemp.ArtCode;
                        linea.ItemDescription = objtemp.OddDescription;
                        if (obj.TypeOrder == 1) linea.Quantity = (double)objtemp.OddQuantity;

                        if (obj.TypeOrder == 3)
                        {
                            linea.U_SYP_CANTSER = 1;
                            linea.U_SYP_UNMED = "SERV";
                        }

                        linea.UnitPrice = (double)objtemp.OddUnitPrice;
                        linea.DiscountPercent = 0;

                        if (obj.TypeOrder == 1) linea.MeasureUnit = objtemp.OddMeasureUnit;
                        linea.TaxCode = objtemp.TaxCode;
                        linea.TaxPercentagePerRow = (double)objtemp.OddTaxPercentage;
                        linea.TaxTotal = (double)objtemp.OddTaxAmount;
                        linea.ShipDate = (DateTime)obj.OrdDate;
                        linea.U_SYP_FECHAR = obj.OrdDate;

                        if (objtemp.ReqID != null) linea.U_SUN_REQID = objtemp.ReqID;
                        linea.AccountCode = objtemp.OddAccount;
                        linea.Currency = objtemp.TypeCurrencyName;
                        linea.Rate = (double)obj.OrdExchangeRateCurrency;
                        linea.CostingCode = objtemp.CceID.ToString();
                        linea.U_SYP_NOMCC = objtemp.CceName;
                        linea.CostingCode2 = objtemp.BslID.ToString();
                        linea.CostingCode3 = objtemp.TypeCostName.ToString();
                        linea.U_SYP_NOMLN = objtemp.BslName;
                        linea.ProjectCode = objtemp.PrjCode;
                        linea.U_SUN_NOMPROY = objtemp.PrjName;
                        linea.U_SYP_NOMTIPO = objtemp.TypeCostName;

                        if (objtemp.OddObservation != null)
                            linea.U_SYP_REQCOMENTARIO = objtemp.OddObservation;

                        if (objtemp.DerNumLine != null)
                            linea.U_SUN_REQLINEA = objtemp.DerNumLine.ToString();

                        linea.DiscountPercent = objtemp.OddDiscountPercentage;

                        // Agregar la línea construida a la lista
                        oOrdendeCompraSAP.DocumentLines.Add(linea);
                    }
                    oOrdendeCompraSAP.SalesPersonCode = (int)obj.OfficePurchase;
                    oOrdendeCompraSAP.Comments = obj.OrdObservation;
                    oOrdendeCompraSAP.U_SYP_CAMPANA = obj.CmpName;
                    if (obj.QuoteNumber != null)
                        oOrdendeCompraSAP.U_SYP_NCOTI = obj.QuoteNumber;
                    oOrdendeCompraSAP.U_SYP_OP = obj.TypePurchaseName;
                    oOrdendeCompraSAP.U_SYP_TCOMPRA = obj.ClassOperationPurchaseName;

                    oOrdendeCompraSAP.DiscountPercent = obj.OrdDiscountPercentage == null ? 0 : obj.OrdDiscountPercentage;

                    oOrdendeCompraSAP.U_SYP_COMENTARIOS = obj.OrdObservation == null ? "" : obj.OrdObservation;
                    if (obj.OrdAttach1 != null && obj.OrdAttach1 != "") oOrdendeCompraSAP.U_SYP_ANEXO1 = @urlAttach + @"\" + obj.OrdAttach1;
                    if (obj.OrdAttach2 != null && obj.OrdAttach2 != "") oOrdendeCompraSAP.U_SYP_ANEXO2 = @urlAttach + @"\" + obj.OrdAttach2;
                    if (obj.OrdAttach3 != null && obj.OrdAttach3 != "") oOrdendeCompraSAP.U_SYP_ANEXO3 = @urlAttach + @"\" + obj.OrdAttach3;
                    if (obj.OrdAttach4 != null && obj.OrdAttach4 != "") oOrdendeCompraSAP.U_SYP_ANEXO4 = @urlAttach + @"\" + obj.OrdAttach4;

                    //Crear campo en SAP
                    if (obj.OrdID != null) oOrdendeCompraSAP.U_SUN_REQID = obj.OrdID;

                    dynamic OutOrdenCompraSAP = new ExpandoObject();

                    try
                    {
                        using (var clientSap = new HttpClient(new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                        }))
                        {
                            string apiUrl = $"{SAP_SERVER}/PurchaseOrders/PurchaseOrders";
                            string jsonData = JsonConvert.SerializeObject(oOrdendeCompraSAP);
                            var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                            var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                            HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                            string responseContent = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                OutOrdenCompraSAP = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                            }
                            else
                            {
                                //var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                                throw new Exception(responseContent);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Log(LogTarget.File, ex);
                        throw;
                    }

                    if (OutOrdenCompraSAP == null)
                    {
                        throw new Exception("Error al enviar los datos a SAP. Verifique la conexión o los datos enviados.");
                    }
                    else
                    {
                        //int OutOrdenCompraSAP = Convert.ToInt32(SAPHelper.Company.GetNewObjectKey());
                        LgsOrderPurchase order = new LgsOrderPurchase();
                        order.DocNumOutput = OutOrdenCompraSAP.DocNum.ToString();
                        order.OrdStatus = (byte)5;
                        obj.DocNumOutput = OutOrdenCompraSAP.DocNum.ToString();

                        order.OrdDocNum = (int)OutOrdenCompraSAP.DocNum;
                        obj.OrdStatus = (byte)5;
                        order.OrdID = obj.OrdID;
                        order.OrdAttach1 = obj.OrdAttach1;
                        order.OrdAttach2 = obj.OrdAttach2;
                        order.OrdAttach3 = obj.OrdAttach3;
                        order.OrdAttach4 = obj.OrdAttach4;
                        order.CmpID = obj.CmpID;
                        order.ConID = obj.ConID;
                        order.DateInput = obj.DateInput;
                        order.DateOutput = obj.DateOutput;
                        order.DocNumInput = obj.DocNumInput;
                        order.ManagerPurchase = obj.ManagerPurchase;
                        order.OfficePurchase = obj.OfficePurchase;
                        order.ClassOperationPurchase = obj.ClassOperationPurchase;
                        order.PytID = obj.PytID;
                        order.OrdCardCode = obj.OrdCardCode;
                        order.OrdCardName = obj.OrdCardName;
                        order.OrdCompra = obj.OrdCompra;
                        order.OrdConti = obj.OrdConti;
                        order.OrdDate = obj.OrdDate;
                        order.OrdDiscountPercentage = obj.OrdDiscountPercentage == null ? 0 : obj.OrdDiscountPercentage;
                        order.OrdDiscuont = obj.OrdDiscuont == null ? 0 : obj.OrdDiscuont;
                        order.OrdDocCur = obj.OrdDocCur;
                        order.OrdDocNum = obj.OrdDocNum;
                        order.OrdDocRate = obj.OrdDocRate == null ? 0 : obj.OrdDocRate;
                        order.OrdDocumentNumber = obj.OrdDocumentNumber;
                        order.OrdExchangeRateCurrency = obj.OrdExchangeRateCurrency == null ? 0 : obj.OrdExchangeRateCurrency;
                        order.OrdObservation = obj.OrdObservation;
                        order.OrdOp = obj.OrdOp;
                        order.OrdSeries = obj.OrdSeries;
                        order.OrdSubTotal = obj.OrdSubTotal == null ? 0 : obj.OrdSubTotal;
                        order.OrdTaxAmount = obj.OrdTaxAmount == null ? 0 : obj.OrdTaxAmount;
                        order.OrdTotal = obj.OrdTotal;
                        order.QuoteNumber = obj.QuoteNumber;
                        order.SecStatus = obj.SecStatus;
                        order.SupCode = obj.SupCode;
                        order.TypeCurrency = obj.TypeCurrency;
                        order.TypeObject = obj.TypeObject;
                        order.TypeOrder = obj.TypeOrder;
                        order.TypePurchase = obj.TypePurchase;
                        order.UsrUpdateID = obj.UsrUpdateID;
                        uow.LogisticsRepository.Attach<LgsOrderPurchase>(order);
                        uow.SaveChanges();
                    }
                    uow.Commit();
                    uow.LogisticsRepository.Lgs_OrderPurchase_SetStatus(obj);
                    return true;

                }
                catch (Exception ex)
                {
                    uow.Rollback();

                    SAPHelper.CloseConection();
                    throw ex;
                }
                //finally
                //{
                //    using (var clientSap = new HttpClient(new HttpClientHandler
                //    {
                //        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                //    }))
                //    {
                //        string apiUrl = $"{SAP_SERVER}/Logout/Logout?sessionID={sessionID}";
                //        var response3 = await clientSap.PostAsync(apiUrl, new StringContent(""));
                //        string json3 = await response3.Content.ReadAsStringAsync();
                //    }
                //}
            }
        }
        #endregion

        public LgsOrderPurchaseCE LgsOrderPurchase_ByOrdID(LgsOrderPurchase dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchase_ByOrdID(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void LgsOrderPurchase_UpdateDetailsAndMovements(int ordID, byte? typeOrder, int requestID)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.LgsOrderPurchase_UpdateDetailsAndMovements(ordID, typeOrder, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public int Lgs_OrderPurchase_VerifyApproved(LgsOrderPurchase obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.Lgs_OrderPurchase_VerifyApproved(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void LgsOrderPurchaseDetail_UpdateAccount(LgsOrderPurchaseDetailCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.LgsOrderPurchaseDetail_UpdateAccount(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}

using Microsoft.AspNet.SignalR.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SAP = SAPbobsCOM;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        //private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        private SAP.ProductionOrders oOrderFabrication;

        #region Packing - Cargar Clientes
        public List<PrfPackingCustomerCE___> PrfPackingCustomer_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingCustomer_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Cargar Ordden de Produccion
        public List<PrfPackingOrderProductionCE___> PrfPackingOrderProduction_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingOrderProduction_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion






        #region Packing - Cargar Lote de Produccion
        public List<PrfPackingLotProductionCE> PrfPackingLotProduction_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingLotProduction_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Cargar Nro Pedido
        public List<PrfPackingOrderCE> PrfPackingOrder_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingOrder_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Serach
        public List<PrfPackingSearchCE> PrfPackingSearch_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingSearch_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Serach Parihuela
        public List<PrfPackingStretcherCE> PrfPackingStretcher_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingStretcher_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Detail
        public List<PrfPackingDetailCE> PrfPackingDetail_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingDetail_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Packing - Paginated 

        public DataTableAdapter PrfPacking_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfPacking_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion

        #region Packing - Save
        public PrfPacking PrfPacking_Save(PrfPacking obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.PltID != 0)
                    {
                        List<PrfPackingDetail> details = obj.itemsDetail;
                        obj.itemsDetail = null;

                        string RcfIDs = "";

                        if (details != null)
                        {
                            foreach (var item in details)
                            {
                                if (item.SecStatus == 1)
                                {
                                    RcfIDs += ", " + item.RcfID.ToString();
                                }
                            }

                        }
                        obj.RcfIDS = RcfIDs;

                        //UwoMaterialListNumberBoxes = 252
                        if (details != null)
                        {
                            int NumberBoxesTotalDetail = 0;
                            int keyNotPallet = 0;
                            string pltIDSTRING = "";

                            foreach (var item in details)
                            {
                                if (item.SecStatus == 1)
                                {
                                    NumberBoxesTotalDetail += item.PldQuantityBoxes.Value;
                                }
                                if (item.PltID != obj.PltID && item.PltID > 0)
                                {
                                    keyNotPallet += 1;
                                    pltIDSTRING += "," + item.PltID.ToString();
                                }
                            }

                            if (NumberBoxesTotalDetail != obj.UwoMaterialListNumberBoxes)
                            {
                                throw new ArgumentException("La suma de cajas de los detalles no coincide con la Plantilla.");
                            }
                            if (keyNotPallet > 0)
                            {
                                throw new ArgumentException("Uno de los Item no pertenece al Pallet,Por Favor verificar.COD " + pltIDSTRING);
                            }

                            for (int i = 0; i < details.Count; i++)
                            {

                                if (details[i].PldID != 0)
                                {
                                    uow.FreshProductionRepository.Attach(details[i]);
                                }
                                else
                                {
                                    details[i].PltID = obj.PltID;
                                    uow.FreshProductionRepository.Add(details[i]);
                                }

                            }


                        }
                        uow.FreshProductionRepository.Attach(obj);

                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfPacking>(obj);
                    }

                    // **Ejecutar procedimiento almacenado si se cumple la condición**
                    if (obj.PltID != 0) // Solo si es una edición
                    {
                        //var existingPrePackingDetail = uow.Query<PrfPalletPrePackingDetail>()                            
                        //     .FirstOrDefault(x => x.PltID == obj.PltID && x.SecStatus == 1);

                        //if (existingPrePackingDetail != null)
                        //{                                                  
                        uow.FreshProductionRepository.PrfPacking_ShipmentDetail_U(obj.PltID, obj.UsrCreateID);
                        //}                        

                    }

                    uow.SaveChangesTransaction();



                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageCreatePacking",
                        "updateWaitingChamber"
                        );
                }
            }
        }

        #endregion

        #region Packing - Listar
        public List<PrfPackingCE> PrfPacking_L(byte TypeDestinity)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfPackingCE> list = uow.FreshProductionRepository.PrfPacking_L(TypeDestinity);

                    return list;
                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Packing - Load Orden de Fabricacion
        public PrfPackingOrderFabricationCE LoadOrderFabrication(int UwoOrderProductionID, SecUserSAPCE userSAP)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    PrfPackingOrderFabricationCE obj = new PrfPackingOrderFabricationCE();

                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                    SAP.Items oItem;

                    //int numberOrderFabrication = 0;
                    double CntPlaneada = 0;

                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    //numberOrderFabrication = UwoOrderProductionID;
                    oRecordset.DoQuery("Select DocEntry, PlannedQty from OWOR where DocNum='" + (UwoOrderProductionID.ToString()) + "'");
                    oItem = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oItems);
                    oOrderFabrication = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oProductionOrders);
                    oOrderFabrication.GetByKey(oRecordset.Fields.Item(0).Value);
                    CntPlaneada = Convert.ToDouble(oRecordset.Fields.Item(1).Value);
                    oItem.GetByKey(oOrderFabrication.ItemNo);

                    obj.ItemCode = oOrderFabrication.ItemNo;
                    obj.ItemName = oItem.ItemName;
                    obj.NormaReparto = oOrderFabrication.DistributionRule + ";" + oOrderFabrication.DistributionRule2 + ";" + oOrderFabrication.DistributionRule3 + ";" + oOrderFabrication.Project;
                    obj.CntPlaneada = CntPlaneada;



                    List<PrfPackingOrderFabricationDetailCE> objDetail = new List<PrfPackingOrderFabricationDetailCE>();

                    for (int i = 0; i <= oOrderFabrication.Lines.Count - 1; i++)
                    {
                        oOrderFabrication.Lines.SetCurrentLine(i);
                        oItem.GetByKey(oOrderFabrication.Lines.ItemNo);

                        PrfPackingOrderFabricationDetailCE items = new PrfPackingOrderFabricationDetailCE();

                        items.mIssueMethod = oOrderFabrication.Lines.ProductionOrderIssueType.ToString();
                        items.mItemCode = oOrderFabrication.Lines.ItemNo;
                        items.mItemName = oItem.ItemName;
                        items.mInventoryUOM = oItem.InventoryUOM;
                        items.mBaseQty = oOrderFabrication.Lines.BaseQuantity;
                        items.mPlannedQty = oOrderFabrication.Lines.PlannedQuantity;
                        items.mOriginNum = oOrderFabrication.ProductionOrderOriginNumber;
                        items.mCardCode = oOrderFabrication.CustomerCode;
                        items.mWarehouse = oOrderFabrication.Lines.Warehouse;

                        objDetail.Add(items);
                        items = null;
                    }

                    obj.itemsDetail = objDetail;
                    return obj;

                }
                catch (Exception ex)
                {
                    SAPHelper.CloseConection();
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public async Task<PrfPackingOrderFabricationCE> LoadOrderFabricationDemo(int UwoOrderProductionID, SecUserSAPCE userSAP)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                userSAP.UssUserCode,
                Encrypter.Decrypt(userSAP.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    PrfPackingOrderFabricationCE obj = new PrfPackingOrderFabricationCE();

                    PrfPackingOrderFabricationDataCE productionOrder = new PrfPackingOrderFabricationDataCE();

                    using (var clientSap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        string apiUrl = $"{SAP_SERVER}/ProductionOrders/ProductionOrders?UwoOrderProductionID={UwoOrderProductionID}&sessionID={sessionID}";
                        var response = await clientSap.GetAsync(apiUrl);

                        if (response.IsSuccessStatusCode)
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            var jObj = JObject.Parse(json);
                            var productionOrderJson = jObj["value"]?.FirstOrDefault();

                            // Deserializa el JToken a un objeto PrfPackingOrderFabricationDataCE
                            if (productionOrderJson != null)
                            {
                                productionOrder = productionOrderJson.ToObject<PrfPackingOrderFabricationDataCE>();
                                Console.WriteLine(productionOrder.ToString());
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron datos en 'value'.");
                            }
                        }
                        else
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            throw new Exception(json);
                        }
                    }

                    double CntPlaneada = 0;

                    CntPlaneada = Convert.ToDouble(productionOrder.PlannedQuantity);

                    obj.ItemCode = productionOrder.ItemNo;
                    obj.NormaReparto = productionOrder.DistributionRule + ";" + productionOrder.DistributionRule2 + ";" + productionOrder.DistributionRule3 + ";" + productionOrder.Project;
                    obj.CntPlaneada = CntPlaneada;

                    List<PrfPackingOrderFabricationDetailCE> objDetail = new List<PrfPackingOrderFabricationDetailCE>();

                    sessionID = SAPSessionHelper.GetValidSession(
                        userSAP.UssUserCode,
                        Encrypter.Decrypt(userSAP.UssPassword),
                        SAP_SERVER,
                        SAP_COMPANY
                    );

                    foreach (var line in productionOrder.ProductionOrderLines)
                    {
                        PrfPackingOrderFabricationDetailCE items = new PrfPackingOrderFabricationDetailCE();
                        PrfPackingOrderFabricationData2CE itemData = new PrfPackingOrderFabricationData2CE();

                        using (var clientSap = new HttpClient(new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                        }))
                        {
                            string apiUrl2 = $"{SAP_SERVER}/Items/Items?ItemCode={line.ItemNo}&sessionID={sessionID}";
                            var response2 = await clientSap.GetAsync(apiUrl2);
                            string json2 = await response2.Content.ReadAsStringAsync();

                            if (response2.IsSuccessStatusCode)
                            {
                                var jObj2 = JObject.Parse(json2);

                                // Deserializa el JToken a un objeto PrfPackingOrderFabricationData2CE
                                if (jObj2 != null)
                                {
                                    itemData = jObj2.ToObject<PrfPackingOrderFabricationData2CE>();
                                    Console.WriteLine(itemData.ToString());
                                }
                                else
                                {
                                    Console.WriteLine("No se encontraron datos en 'value'.");
                                }
                            }
                            else
                            {
                                throw new Exception(json2);
                            }
                        }

                        items.mIssueMethod = line.ProductionOrderIssueType;
                        items.mItemCode = line.ItemNo;
                        items.mItemName = line.ItemName;
                        items.mInventoryUOM = itemData.InventoryUOM;
                        items.mBaseQty = line.BaseQuantity;
                        items.mPlannedQty = line.PlannedQuantity;
                        items.mOriginNum = productionOrder.ProductionOrderOriginNumber.Value;
                        items.mCardCode = productionOrder.CustomerCode;
                        items.mWarehouse = line.Warehouse;

                        objDetail.Add(items);
                    }

                    obj.itemsDetail = objDetail;
                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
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

        #region Packing - Grabar SAP

        public bool PrfPackingSAP_Save(PrfPackingSAP obj, SecUserSAPCE userSAP)
        {
            bool save = false;
            string KeyOrderProduction = "";

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    int retval = 0;
                    int errcode = 0;
                    string errmsg = "";

                    int i;



                    uow.BeginTransaction();


                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    SAPbobsCOM.UserTable oUserTablePalletDetail;

                    var conect = SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

                    if (conect != 0)
                    {
                        uow.Dispose();
                        throw new Exception("Error de conexión a SAP");
                    }


                    SAPHelper.Company.StartTransaction();

                    #region Creando Orden

                    SAP.ProductionOrders oOrderProduction;
                    //SAP.ProductionOrders oOrderFabrication;

                    oRecordset.DoQuery("Select DocEntry, PlannedQty from OWOR where DocNum='" + (obj.UwoOrderProductionID.ToString()) + "'");
                    oOrderFabrication = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oProductionOrders);
                    oOrderFabrication.GetByKey(oRecordset.Fields.Item(0).Value);

                    //generado = oOrderFabrication.GetByKey(oRecordset.Fields.Item(0).Value);

                    oOrderProduction = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oProductionOrders);


                    oOrderProduction.ItemNo = obj.UwoMaterialListID;
                    oOrderProduction.UserFields.Fields.Item("U_SYP_NUMOBMA").Value = obj.UwoOrderProductionID.ToString();
                    //oOrderProduction.UserFields.Fields.Item("U_SYP_ESTADO").Value = "P";
                    oOrderProduction.PlannedQuantity = obj.CntPlaneadaStandar; //Convert.ToDouble(CntPlaneada)
                    oOrderProduction.DueDate = obj.PltDate;
                    oOrderProduction.PostingDate = obj.PltDate;

                    oOrderProduction.DistributionRule = oOrderFabrication.DistributionRule;
                    oOrderProduction.DistributionRule2 = oOrderFabrication.DistributionRule2;
                    oOrderProduction.DistributionRule3 = oOrderFabrication.DistributionRule3;

                    if (oOrderProduction.DistributionRule3 == "" || oOrderProduction.DistributionRule3 == null)
                    { oOrderProduction.DistributionRule3 = "CV"; }

                    oOrderProduction.Project = oOrderFabrication.Project;

                    if (oOrderProduction.Project == "" || oOrderProduction.Project == null)
                    { oOrderProduction.Project = "00000"; }

                    int manualCount = 0;

                    foreach (var item in obj.itemsDetail)
                    {
                        oOrderProduction.Lines.ItemNo = item.mItemCode;

                        oOrderProduction.Lines.DistributionRule = oOrderProduction.DistributionRule;
                        oOrderProduction.Lines.DistributionRule2 = oOrderProduction.DistributionRule2;
                        oOrderProduction.Lines.DistributionRule3 = oOrderProduction.DistributionRule3;

                        oOrderProduction.Lines.Project = oOrderProduction.Project;

                        oOrderProduction.Lines.PlannedQuantity = Convert.ToDouble(item.mPlannedQty);

                        if (item.mIssueMethod == "im_Backflush")
                        {
                            oOrderProduction.Lines.ProductionOrderIssueType = SAPbobsCOM.BoIssueMethod.im_Backflush;
                        }
                        else
                        {
                            oOrderProduction.Lines.ProductionOrderIssueType = SAPbobsCOM.BoIssueMethod.im_Manual;
                            manualCount = manualCount + 1;
                        }
                        oOrderProduction.Lines.Add();
                    }


                    retval = oOrderProduction.Add();
                    KeyOrderProduction = SAPHelper.Company.GetNewObjectKey();

                    if (KeyOrderProduction == "")
                    {
                        uow.Dispose();
                        throw new Exception("Orden de producción vacia");
                    }

                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out errcode, out errmsg);
                        throw new Exception("Creacion de Orden: " + errmsg);
                    }

                    #endregion

                    #region Actualizando Orden

                    oOrderProduction.GetByKey(Int32.Parse(KeyOrderProduction));
                    oOrderProduction.ProductionOrderStatus = SAPbobsCOM.BoProductionOrderStatusEnum.boposReleased;
                    i = 0;

                    foreach (var item in obj.itemsDetail)
                    {
                        oOrderProduction.Lines.SetCurrentLine(i);
                        oOrderProduction.Lines.PlannedQuantity = item.mPlannedQty;
                        i = i + 1;
                    }

                    retval = oOrderProduction.Update();
                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out errcode, out errmsg);
                        throw new Exception("Actualizando Orden: " + errmsg);
                    }

                    #endregion

                    #region Entregando Componentes

                    oOrderProduction.GetByKey(Int32.Parse(KeyOrderProduction));
                    SAPbobsCOM.Documents oArticleProduction;


                    oArticleProduction = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
                    oArticleProduction.DocDate = obj.PltDate;

                    i = 0;

                    int f = 0;

                    foreach (var item in obj.itemsDetail)
                    {
                        oOrderProduction.Lines.SetCurrentLine(i);

                        if (oOrderProduction.Lines.ProductionOrderIssueType == SAP.BoIssueMethod.im_Manual)
                        {
                            oArticleProduction.Lines.BaseLine = oOrderProduction.Lines.LineNumber;
                            oArticleProduction.Lines.BaseEntry = Int32.Parse(KeyOrderProduction);
                            oArticleProduction.Lines.BaseType = 0;
                            oArticleProduction.Lines.Quantity = Convert.ToDouble(item.mPlannedQty);
                            oArticleProduction.Lines.WarehouseCode = item.mWarehouse;

                            oArticleProduction.Lines.CostingCode = oOrderProduction.DistributionRule;
                            oArticleProduction.Lines.CostingCode2 = oOrderProduction.DistributionRule2;
                            oArticleProduction.Lines.CostingCode3 = oOrderProduction.DistributionRule3;

                            oArticleProduction.Lines.ProjectCode = oOrderProduction.Project;

                            //oOrderProduction.Lines.SetCurrentLine(i);

                            if (f < manualCount - 1 && i < oOrderProduction.Lines.Count - 1 && oOrderProduction.Lines.ProductionOrderIssueType == SAPbobsCOM.BoIssueMethod.im_Manual)
                            {
                                oArticleProduction.Lines.Add();
                                f = f + 1;
                            }
                        }
                        i = i + 1;
                    }


                    retval = oArticleProduction.Add();
                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out errcode, out errmsg);
                        throw new Exception("Entrega de Componentes: " + errmsg);
                    }

                    #endregion

                    #region Terminacion Report

                    oOrderProduction.GetByKey(Int32.Parse(KeyOrderProduction));
                    SAPbobsCOM.Documents oReceiptProd;
                    oReceiptProd = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                    oReceiptProd.DocDate = obj.PltDate;
                    oReceiptProd.Lines.BaseType = 0;
                    oReceiptProd.Lines.Quantity = Convert.ToDouble(obj.CntPlaneadaStandar);
                    oReceiptProd.Lines.BaseEntry = Int32.Parse(KeyOrderProduction);
                    oReceiptProd.Lines.BatchNumbers.BatchNumber = obj.PltID;
                    oReceiptProd.Lines.BatchNumbers.Quantity = Convert.ToDouble(obj.CntPlaneadaStandar);

                    oReceiptProd.Lines.CostingCode = oOrderProduction.DistributionRule;
                    oReceiptProd.Lines.CostingCode2 = oOrderProduction.DistributionRule2;
                    oReceiptProd.Lines.CostingCode3 = oOrderProduction.DistributionRule3;

                    oReceiptProd.Lines.ProjectCode = oOrderProduction.Project;

                    retval = oReceiptProd.Add();
                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out errcode, out errmsg);
                        throw new Exception("Terminacion Report: " + errmsg);
                    }

                    #endregion

                    #region Actualizar Orden de Fabricacion Base

                    int NumeroOrdenFabricacion;
                    int NumeroPalletsTerminados;
                    oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    NumeroOrdenFabricacion = obj.UwoOrderProductionID;
                    oRecordset.DoQuery("Select DocEntry from OWOR where DocNum='" + NumeroOrdenFabricacion.ToString() + "'");
                    oOrderProduction = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oProductionOrders);
                    oOrderProduction.GetByKey(oRecordset.Fields.Item(0).Value);
                    NumeroPalletsTerminados = oOrderProduction.UserFields.Fields.Item("U_SYP_NPTOFB").Value;
                    oOrderProduction.UserFields.Fields.Item("U_SYP_NPTOFB").Value = NumeroPalletsTerminados + 1;


                    retval = oOrderProduction.Update();
                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out errcode, out errmsg);
                        throw new Exception("Actualizar Orden de Fabricacion Base: " + errmsg);
                    }

                    #endregion

                    //oOrderProduction.GetByKey(Int32.Parse(KeyOrderProduction));

                    #region

                    string pos;
                    string strQuery;
                    i = 1;
                    //string tVariedad = "";
                    //string tCalibre = "";
                    //string tCajas = "";
                    //string tFPB = "";

                    double newCode;
                    oUserTablePalletDetail = SAPHelper.Company.UserTables.Item("SYP_PALLETDET");


                    //Cambiar
                    foreach (var item in obj.itemsDetail)
                    {
                        if (i <= 1)
                        {
                            pos = "";
                        }
                        else
                        {
                            pos = i.ToString();
                        }
                        strQuery = "";
                        strQuery = "UPDATE [DBO].[OIBT] SET U_SYP_NUMPED='" + obj.OrdID.ToString() + "'  WHERE BatchNum ='" + obj.PltID.ToString() + "'";
                        //strQuery = "UPDATE [DBO].[OIBT] SET U_SYP_NUMPED='" + obj.OrdID.ToString() + "', U_SYP_FRUTA" + pos + " = '" + obj.TypeCultiveName + "', U_SYP_FPB" + pos + " = '" + obj.PltFruitxBoxe + "',U_SYP_NROCAJAS" + pos + " = '" + obj.UwoMaterialListNumberBoxes + "',U_SYP_VARIEDAD" + pos + " = '" + obj.VrtName + "',U_SYP_CALIDAD" + pos + " = '" + obj.TypeQualityPalletName + "',U_SYP_CALIBRE" + pos + " = '" + obj.TypeCaliberName + "'  WHERE BatchNum ='" + obj.PltID.ToString() + "'";
                        oRecordset.DoQuery(strQuery);

                        newCode = newCodeTableUser();
                        oUserTablePalletDetail.Code = newCode.ToString();
                        oUserTablePalletDetail.Name = newCode.ToString();

                        oUserTablePalletDetail.UserFields.Fields.Item("U_SYP_CODPALETA").Value = obj.PltID;
                        oUserTablePalletDetail.UserFields.Fields.Item("U_SYP_FECEMPAQUE").Value = obj.PltDate.ToShortDateString();

                        oUserTablePalletDetail.UserFields.Fields.Item("U_SYP_CODLOTE").Value = obj.RcfID.ToString();

                        oUserTablePalletDetail.Add();

                        i = i + 1;
                    }
                    #endregion

                    SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    SAPHelper.Company.Disconnect();

                    //SAPHelper.CloseConection();
                    uow.Commit();

                    save = true;
                    return true;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    //uow.Rollback();
                    //SAPHelper.CloseConection();
                    //SAPHelper.Company.Disconnect();
                    throw ex;
                }
                finally
                {
                    if (!save)
                    {
                        uow.Rollback();
                    }
                    SAPHelper.CloseConection();
                    SAPHelper.Company.Disconnect();
                    if (save)
                    {
                        PrfPackingUpdateStateSAP(Int32.Parse(obj.PltID), KeyOrderProduction);
                    }

                }

            }

        }
        #endregion
        public async Task<bool> PrfPackingSAP_SaveDemo(PrfPackingSAP obj, SecUserSAPCE userSAP)
        {
            PrfPackingSAPProgress progress = null;
            string sessionID = null;

            // Validación inicial
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    PrfPackingSAP dta = uow.FreshProductionRepository.PrfPackingValidationSAP(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw;
            }

            // Adquirir bloqueo y validar concurrencia
            using (IFreshProductionUoW uowLock = GetUoWInstance())
            {
                try
                {
                    uowLock.BeginTransaction();

                    // 1. Obtener o crear progreso CON BLOQUEO
                    progress = GetOrCreateProgressWithLock(obj.PltID, obj.UwoOrderProductionID, userSAP.UssUserCode, obj.UsrCreateID, uowLock);

                    // 2. Validar concurrencia
                    ValidateConcurrency(progress);

                    // 3. Marcar como PROCESSING
                    progress.PspProcessingStatus = 2;
                    progress.PspProcessingStartTime = DateTime.Now;
                    progress.PspProcessingUserID = userSAP.UssUserCode;

                    SaveProgress(progress, uowLock, obj.UsrCreateID);

                    uowLock.Commit(); // Liberar bloqueo
                }
                catch (Exception ex)
                {
                    uowLock.Rollback();
                    throw;
                }
            }

            // Ejecutar operaciones SAP de forma idempotente
            try
            {
                sessionID = SAPSessionHelper.GetValidSession(
                    userSAP.UssUserCode,
                    Encrypter.Decrypt(userSAP.UssPassword),
                    SAP_SERVER,
                    SAP_COMPANY
                );

                // Obtener datos de la orden de fabricación base
                PrfPackingOrderFabricationDataCE oOrderFabrication = await GetOrderFabricationData(obj.UwoOrderProductionID, sessionID);

                // PASO 1: Crear o Obtener Orden de Producción
                dynamic oOrderProduction2 = await Step1_CreateOrGetProductionOrder(obj, oOrderFabrication, sessionID, progress);

                // PASO 2: Liberar Orden de Producción
                await Step2_ReleaseProductionOrder(oOrderProduction2, sessionID, progress);

                // PASO 3: Crear Salida de Inventario
                await Step3_CreateInventoryExit(obj, oOrderProduction2, sessionID, progress);

                // PASO 4: Crear Entrada de Inventario
                await Step4_CreateInventoryEntry(obj, oOrderProduction2, sessionID, progress);

                // PASO 5: Actualizar Orden Base
                await Step5_UpdateBaseOrder(obj, oOrderProduction2, sessionID, progress);

                // PASO 6: Actualizar Base de Datos Local
                await Step6_UpdateLocalDatabase(obj, progress);

                // Marcar como completado y limpiar

                // Marcar como completado y limpiar

                using (IFreshProductionUoW uowFinal = GetUoWInstance())
                {
                    progress.PspProcessingStatus = 3; // COMPLETED
                    progress.PspStatus = 0;        // 0 = Archived/Completed
                    SaveProgress(progress, uowFinal);
                }


                return true;
            }
            catch (Exception ex)
            {
                // Guardar error en progreso (4 = FAILED)
                using (IFreshProductionUoW uowError = GetUoWInstance())
                {
                    if (progress != null)
                    {
                        progress.PspProcessingStatus = 4; // FAILED
                        SaveProgressError(progress, ex, uowError);
                    }
                }

                throw;
            }
        }

        #region SAP Steps - Idempotent Operations
        private async Task<PrfPackingOrderFabricationDataCE> GetOrderFabricationData(int uwoOrderProductionID, string sessionID)
        {
            using (var clientSap = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            }))
            {
                string apiUrl = $"{SAP_SERVER}/ProductionOrders/ProductionOrders?UwoOrderProductionID={uwoOrderProductionID}&sessionID={sessionID}";
                var response = await clientSap.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var jObj = JObject.Parse(json);
                    var productionOrderJson = jObj["value"]?.FirstOrDefault();

                    if (productionOrderJson != null)
                    {
                        return productionOrderJson.ToObject<PrfPackingOrderFabricationDataCE>();
                    }
                    throw new Exception("No se encontraron datos de la orden de fabricación");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al obtener orden de fabricación: {error}");
                }
            }
        }

        private async Task<dynamic> Step1_CreateOrGetProductionOrder(
            PrfPackingSAP obj,
            PrfPackingOrderFabricationDataCE oOrderFabrication,
            string sessionID,
            PrfPackingSAPProgress progress)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                // Si ya fue creada, obtenerla y verificar su estado
                if (progress.PspIsProductionOrderCreated && progress.PspProductionOrderAbsEntry.HasValue)
                {

                    using (var clientSap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        string filterUrl = $"{SAP_SERVER}/ProductionOrders/List?filter=AbsoluteEntry eq {progress.PspProductionOrderAbsEntry}&sessionID={Uri.EscapeDataString(sessionID)}";
                        var response = await clientSap.GetAsync(filterUrl);
                        string responseContent = await response.Content.ReadAsStringAsync();
                        var jObj = JObject.Parse(responseContent);
                        var valueList = jObj["value"] as JArray;

                        if (valueList != null && valueList.Count > 0)
                        {
                            var existingOrder = JsonConvert.DeserializeObject<ExpandoObject>(valueList[0].ToString());
                            var dict = (IDictionary<string, object>)existingOrder;
                            string status = dict.ContainsKey("ProductionOrderStatus") ? dict["ProductionOrderStatus"].ToString() : "";
                            string orderType = dict.ContainsKey("ProductionOrderType") ? dict["ProductionOrderType"].ToString() : "";

                            // Si NO está cancelada ni cerrada, y NO es de desmontaje (Disassembly), la retornamos y seguimos
                            if (status != "boposCancelled" && status != "boposClosed" && orderType != "bopotDisassembly")
                            {
                                return existingOrder;
                            }

                            // Si está cancelada, cerrada o es de desmontaje, limpiamos la referencia y dejamos que el código siga para crear una nueva
                            progress.PspIsProductionOrderCreated = false;
                            progress.PspProductionOrderAbsEntry = null;
                            SaveProgress(progress, uow);
                        }
                    }
                }

                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string filterUrl = $"{SAP_SERVER}/ProductionOrders/List?filter=U_SUN_PLTID eq '{obj.PltID}'&sessionID={Uri.EscapeDataString(sessionID)}";
                    HttpResponseMessage responseCheck = await clientSap.GetAsync(filterUrl);

                    if (responseCheck.IsSuccessStatusCode)
                    {
                        string responseCheckContent = await responseCheck.Content.ReadAsStringAsync();
                        var jObj = JObject.Parse(responseCheckContent);
                        var valueList = jObj["value"] as JArray;

                        if (valueList != null && valueList.Count > 0)
                        {
                            // Buscamos si existe alguna válida (NO cancelada/cerrada y NO de desmontaje)
                            foreach (var itemVal in valueList)
                            {
                                var existingOrder = JsonConvert.DeserializeObject<ExpandoObject>(itemVal.ToString());
                                var dict = (IDictionary<string, object>)existingOrder;
                                string status = dict.ContainsKey("ProductionOrderStatus") ? dict["ProductionOrderStatus"].ToString() : "";
                                string orderType = dict.ContainsKey("ProductionOrderType") ? dict["ProductionOrderType"].ToString() : "";

                                if (status != "boposCancelled" && status != "boposClosed" && orderType != "bopotDisassembly")
                                {
                                    // Encontramos una válida, la usamos
                                    progress.PspProductionOrderAbsEntry = Convert.ToInt32(dict["AbsoluteEntry"]);
                                    progress.PspIsProductionOrderCreated = true;
                                    SaveProgress(progress, uow);
                                    
                                    return existingOrder;
                                }
                            }
                        }
                    }

                    dynamic oOrderProduction = new ExpandoObject();
                    oOrderProduction.ProductionOrderLines = new List<dynamic>();

                    oOrderProduction.ItemNo = obj.UwoMaterialListID;
                    oOrderProduction.U_SYP_NUMOBMA = obj.UwoOrderProductionID.ToString();
                    oOrderProduction.PlannedQuantity = obj.CntPlaneadaStandar;
                    oOrderProduction.DueDate = obj.PltDate;
                    oOrderProduction.PostingDate = obj.PltDate;
                    oOrderProduction.DistributionRule = oOrderFabrication.DistributionRule;
                    oOrderProduction.DistributionRule2 = oOrderFabrication.DistributionRule2;
                    oOrderProduction.DistributionRule3 = string.IsNullOrEmpty(oOrderFabrication.DistributionRule3) ? "CV" : oOrderFabrication.DistributionRule3;
                    oOrderProduction.Project = string.IsNullOrEmpty(oOrderFabrication.Project) ? "00000" : oOrderFabrication.Project;
                    oOrderProduction.U_SUN_PLTID = obj.PltID;

                    foreach (var item in obj.itemsDetail)
                    {
                        dynamic linea = new ExpandoObject();
                        linea.ItemNo = item.mItemCode;
                        linea.DistributionRule = oOrderProduction.DistributionRule;
                        linea.DistributionRule2 = oOrderProduction.DistributionRule2;
                        linea.DistributionRule3 = oOrderProduction.DistributionRule3;
                        linea.Project = oOrderProduction.Project;
                        linea.PlannedQuantity = Convert.ToDouble(item.mPlannedQty);
                        linea.ProductionOrderIssueType = item.mIssueMethod == "im_Backflush" ? "im_Backflush" : "im_Manual";
                        oOrderProduction.ProductionOrderLines.Add(linea);
                    }

                    string apiUrl = $"{SAP_SERVER}/ProductionOrders/ProductionOrders";
                    string jsonData = JsonConvert.SerializeObject(oOrderProduction);
                    var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                    HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var createdOrder = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                        var dict = (IDictionary<string, object>)createdOrder;

                        progress.PspProductionOrderAbsEntry = Convert.ToInt32(dict["AbsoluteEntry"]);
                        progress.PspIsProductionOrderCreated = true;
                        SaveProgress(progress, uow);

                        return createdOrder;
                    }
                    else
                    {
                        throw new Exception($"Error al crear orden de producción: {responseContent}");
                    }
                }
            }
        }

        private async Task Step2_ReleaseProductionOrder(dynamic oOrderProduction2, string sessionID, PrfPackingSAPProgress progress)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string checkUrl = $"{SAP_SERVER}/ProductionOrders/List?filter=AbsoluteEntry eq {oOrderProduction2.AbsoluteEntry}&sessionID={Uri.EscapeDataString(sessionID)}";
                    var responseCheck = await clientSap.GetAsync(checkUrl);
                    
                    if (responseCheck.IsSuccessStatusCode)
                    {
                        string jsonCheck = await responseCheck.Content.ReadAsStringAsync();
                        var jObjCheck = JObject.Parse(jsonCheck);
                        var valueList = jObjCheck["value"] as JArray;

                        if (valueList != null && valueList.Count > 0)
                        {
                            var prodOrderCheck = valueList[0];
                            string currentStatus = prodOrderCheck["ProductionOrderStatus"]?.ToString();
                            
                            // Si ya está liberada, marcamos y salimos
                            if (currentStatus == "boposReleased")
                            {
                                if (!progress.PspIsProductionOrderReleased)
                                {
                                    progress.PspIsProductionOrderReleased = true;
                                    SaveProgress(progress, uow);
                                }
                                return;
                            }

                            if (currentStatus == "boposCancelled" || currentStatus == "boposClosed")
                            {
                                throw new Exception($"La orden de producción {oOrderProduction2.AbsoluteEntry} está en estado '{currentStatus}' y no se puede liberar.");
                            }
                        }
                    }

                    // Intentar liberar si no está liberada
                    oOrderProduction2.ProductionOrderStatus = "boposReleased";

                    string apiUrl = $"{SAP_SERVER}/ProductionOrders/ProductionOrders2?AbsoluteEntry={oOrderProduction2.AbsoluteEntry}&sessionID={sessionID}";
                    
                    // Solo enviamos el estado para evitar conflictos con otros campos
                    dynamic patchBody = new ExpandoObject();
                    patchBody.ProductionOrderStatus = "boposReleased";

                    string jsonData = JsonConvert.SerializeObject(patchBody);

                    var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), apiUrl)
                    {
                        Content = jsonContent
                    };

                    HttpResponseMessage response = await clientSap.SendAsync(patchRequest);

                    if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    {
                        // Esperar y verificar que realmente se liberó en SAP
                        int retries = 0;
                        bool verified = false;
                        while (retries < 5 && !verified)
                        {
                            await Task.Delay(500); // Esperar 500ms
                            var responseVerify = await clientSap.GetAsync(checkUrl);
                            if (responseVerify.IsSuccessStatusCode)
                            {
                                string jsonVerify = await responseVerify.Content.ReadAsStringAsync();
                                var jObjVerify = JObject.Parse(jsonVerify);
                                var valueListVerify = jObjVerify["value"] as JArray;
                                if (valueListVerify != null && valueListVerify.Count > 0)
                                {
                                    var prodOrderVerify = valueListVerify[0];
                                    if (prodOrderVerify["ProductionOrderStatus"]?.ToString() == "boposReleased")
                                    {
                                        verified = true;
                                    }
                                }
                            }
                            retries++;
                        }

                        if (!verified)
                        {
                            throw new Exception($"La orden {oOrderProduction2.AbsoluteEntry} se envió a liberar pero SAP no reporta estado 'Released' tras 2.5 segundos.");
                        }

                        progress.PspIsProductionOrderReleased = true;
                        SaveProgress(progress, uow);
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Error al liberar orden: {error}");
                    }
                }
            }
        }

        private async Task Step3_CreateInventoryExit(PrfPackingSAP obj, dynamic oOrderProduction2, string sessionID, PrfPackingSAPProgress progress)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                // Verificar si ya existe
                int docEntryExit = uow.FreshProductionRepository.GetDocEntryInventoryGenExit(Convert.ToInt32(oOrderProduction2.AbsoluteEntry));

                if (docEntryExit > 0 || progress.PspIsInventoryExitCreated)
                {
                    progress.PspInventoryExitDocEntry = docEntryExit;
                    progress.PspIsInventoryExitCreated = true;
                    SaveProgress(progress, uow);
                    return;
                }

                dynamic oArticleProduction = new ExpandoObject();
                oArticleProduction.DocumentLines = new List<dynamic>();
                oArticleProduction.DocDate = obj.PltDate;

                var usedLineNumbers = new HashSet<int>();

                foreach (var item in obj.itemsDetail)
                {
                    dynamic currentLine = null;

                    // Para evitar errores en SAP por las posiciones de las líneas de la orden,
                    // buscamos la línea correspondiente por el ItemCode en lugar del índice.
                    var sapLines = oOrderProduction2.ProductionOrderLines as IEnumerable<dynamic>;
                    if (sapLines != null)
                    {
                        foreach (var sapLine in sapLines)
                        {
                            int lineNum = Convert.ToInt32(sapLine.LineNumber);
                            string itemNo = sapLine.ItemNo != null ? sapLine.ItemNo.ToString() : "";

                            if (!usedLineNumbers.Contains(lineNum) && itemNo == item.mItemCode.ToString())
                            {
                                currentLine = sapLine;
                                usedLineNumbers.Add(lineNum);
                                break;
                            }
                        }
                    }
                    else
                    {
                        // Fallback in case of Newtonsoft.Json.Linq.JArray
                        var jArrayLines = oOrderProduction2.ProductionOrderLines as Newtonsoft.Json.Linq.JArray;
                        if (jArrayLines != null)
                        {
                            foreach (dynamic sapLine in jArrayLines)
                            {
                                int lineNum = Convert.ToInt32(sapLine.LineNumber);
                                string itemNo = sapLine.ItemNo != null ? sapLine.ItemNo.ToString() : "";

                                if (!usedLineNumbers.Contains(lineNum) && itemNo == item.mItemCode.ToString())
                                {
                                    currentLine = sapLine;
                                    usedLineNumbers.Add(lineNum);
                                    break;
                                }
                            }
                        }
                    }

                    if (currentLine != null)
                    {
                        string issueType = currentLine.ProductionOrderIssueType != null ? currentLine.ProductionOrderIssueType.ToString() : "";

                        if (issueType == "im_Manual")
                        {
                            dynamic linea = new ExpandoObject();
                            linea.BaseLine = currentLine.LineNumber;
                            linea.BaseEntry = oOrderProduction2.AbsoluteEntry;
                            linea.BaseType = 0;
                            linea.Quantity = Convert.ToDouble(item.mPlannedQty);
                            linea.WarehouseCode = item.mWarehouse;
                            linea.CostingCode = oOrderProduction2.DistributionRule;
                            linea.CostingCode2 = oOrderProduction2.DistributionRule2;
                            linea.CostingCode3 = oOrderProduction2.DistributionRule3;
                            linea.ProjectCode = oOrderProduction2.Project;
                            oArticleProduction.DocumentLines.Add(linea);
                        }
                    }
                    else
                    {
                        throw new Exception($"No se encontró la línea correspondiente al componente {item.mItemCode} en la orden de SAP.");
                    }
                }

                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string apiUrl = $"{SAP_SERVER}/InventoryGenExits2/InventoryGenExits";
                    string jsonData = JsonConvert.SerializeObject(oArticleProduction);
                    var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                    HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var result = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                        var dict = (IDictionary<string, object>)result;

                        progress.PspInventoryExitDocEntry = Convert.ToInt32(dict["DocEntry"]);
                        progress.PspIsInventoryExitCreated = true;
                        SaveProgress(progress, uow);

                    }
                    else
                    {
                        throw new Exception($"Error al crear salida de inventario: {responseContent}");
                    }
                }
            }
        }

        private async Task Step4_CreateInventoryEntry(PrfPackingSAP obj, dynamic oOrderProduction2, string sessionID, PrfPackingSAPProgress progress)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                // Verificar si ya existe
                int docEntryEntry = uow.FreshProductionRepository.GetDocEntryInventoryGenEntry(Convert.ToInt32(oOrderProduction2.AbsoluteEntry));

                if (docEntryEntry > 0 || progress.PspIsInventoryEntryCreated)
                {
                    progress.PspInventoryEntryDocEntry = docEntryEntry;
                    progress.PspIsInventoryEntryCreated = true;
                    SaveProgress(progress, uow);
                    return;
                }

                dynamic oReceiptProd = new ExpandoObject();
                oReceiptProd.DocumentLines = new List<dynamic>();
                oReceiptProd.DocDate = obj.PltDate;

                dynamic linea2 = new ExpandoObject();
                linea2.BaseType = 0;
                linea2.Quantity = Convert.ToDouble(obj.CntPlaneadaStandar);
                linea2.BaseEntry = oOrderProduction2.AbsoluteEntry;

                dynamic batchNumber = new ExpandoObject();
                batchNumber.BatchNumber = obj.PltID;
                batchNumber.Quantity = Convert.ToDouble(obj.CntPlaneadaStandar);
                linea2.BatchNumbers = new List<dynamic> { batchNumber };

                linea2.CostingCode = oOrderProduction2.DistributionRule;
                linea2.CostingCode2 = oOrderProduction2.DistributionRule2;
                linea2.CostingCode3 = oOrderProduction2.DistributionRule3;
                linea2.ProjectCode = oOrderProduction2.Project;

                oReceiptProd.DocumentLines.Add(linea2);

                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string apiUrl = $"{SAP_SERVER}/InventoryGenEntries2/InventoryGenEntries";
                    string jsonData = JsonConvert.SerializeObject(oReceiptProd);
                    var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                    HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var result = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                        var dict = (IDictionary<string, object>)result;

                        progress.PspInventoryEntryDocEntry = Convert.ToInt32(dict["DocEntry"]);
                        progress.PspIsInventoryEntryCreated = true;
                        SaveProgress(progress, uow);

                    }
                    else
                    {
                        throw new Exception($"Error al crear entrada de inventario: {responseContent}");
                    }
                }
            }
        }

        private async Task Step5_UpdateBaseOrder(PrfPackingSAP obj, dynamic oOrderProduction2, string sessionID, PrfPackingSAPProgress progress)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                if (progress.PspIsBaseOrderUpdated)
                {
                    return;
                }

                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string apiUrl = $"{SAP_SERVER}/ProductionOrders/ProductionOrders?UwoOrderProductionID={obj.UwoOrderProductionID}&sessionID={sessionID}";
                    var response = await clientSap.GetAsync(apiUrl);
                    string json = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var jObj = JObject.Parse(json);
                        var productionOrderJson = jObj["value"]?.FirstOrDefault();

                        if (productionOrderJson != null)
                        {
                            var productionOrderBase = productionOrderJson.ToObject<PrfPackingOrderFabricationDataCE>();

                            int numeroPalletsTerminados = 0;
                            if (!string.IsNullOrEmpty(productionOrderBase.U_SYP_NPTOFB))
                            {
                                numeroPalletsTerminados = int.Parse(productionOrderBase.U_SYP_NPTOFB);
                            }

                            productionOrderBase.U_SYP_NPTOFB = (numeroPalletsTerminados + 1).ToString();

                            string apiUrl2 = $"{SAP_SERVER}/ProductionOrders/ProductionOrders?AbsoluteEntry={oOrderProduction2.AbsoluteEntry}&sessionID={sessionID}";
                            string jsonData = JsonConvert.SerializeObject(productionOrderBase, new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Ignore
                            });

                            var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                            var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), apiUrl2)
                            {
                                Content = jsonContent
                            };

                            HttpResponseMessage response2 = await clientSap.SendAsync(patchRequest);

                            if (response2.IsSuccessStatusCode || response2.StatusCode == System.Net.HttpStatusCode.NoContent)
                            {
                                progress.PspIsBaseOrderUpdated = true;
                                SaveProgress(progress, uow);
                            }
                            else
                            {
                                string error = await response2.Content.ReadAsStringAsync();
                                throw new Exception($"Error al actualizar orden base: {error}");
                            }
                        }
                        else
                        {
                            throw new Exception("No se encontró la orden de fabricación base");
                        }
                    }
                    else
                    {
                        throw new Exception($"Error al obtener orden base: {json}");
                    }
                }
            }
        }

        private async Task Step6_UpdateLocalDatabase(PrfPackingSAP obj, PrfPackingSAPProgress progress)
        {
            if (progress.PspIsLocalDBUpdated)
            {
                return;
            }

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    foreach (var item in obj.itemsDetail)
                    {
                        PrfSAPServiceLayer objSAP = new PrfSAPServiceLayer();
                        objSAP.OrdID = obj.OrdID.ToString();
                        objSAP.PltID = obj.PltID;
                        objSAP.U_SYP_CODPALETA = obj.PltID;
                        objSAP.U_SYP_FECEMPAQUE = obj.PltDate.ToShortDateString();
                        objSAP.U_SYP_CODLOTE = obj.RcfID.ToString();

                        uow.FreshProductionRepository.PrfSapServiceLayer(objSAP);
                    }

                    uow.FreshProductionRepository.PrfPackingUpdateStateSAP(Int32.Parse(obj.PltID), "");

                    progress.PspIsLocalDBUpdated = true;
                    SaveProgress(progress, uow);

                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw;
                }
            }

            await Task.CompletedTask;
        }

        #endregion

        #region SAP Progress Tracking - Helper Methods

        private PrfPackingSAPProgress GetOrCreateProgressWithLock(string pltID, int uwoOrderProductionID, string userID, int usrCreateID, IFreshProductionUoW uow)
        {
            var progress = uow.FreshProductionRepository.GetSAPProgressWithLock(pltID);

            if (progress == null)
            {
                progress = new PrfPackingSAPProgress
                {
                    PltID = pltID,
                    UwoOrderProductionID = uwoOrderProductionID,
                    PspProcessingStatus = 1, // IDLE
                    PspStatus = 1,        // Active
                    PspRetryCount = 0,
                    SecStatus = 1,
                    UsrCreateID = usrCreateID, // Guardamos el usuario creador
                    PspProcessingUserID = userID // Y el usuario de SAP que procesa
                };
                uow.FreshProductionRepository.SaveSAPProgress(progress);

                // Volver a obtener con el ID generado
                progress = uow.FreshProductionRepository.GetSAPProgressWithLock(pltID);
            }

            return progress;
        }

        private void ValidateConcurrency(PrfPackingSAPProgress progress)
        {
            if (progress.PspProcessingStatus == 2)
            {
                // Verificar si ha pasado el timeout (5 minutos)
                if (progress.PspProcessingStartTime.HasValue)
                {
                    var elapsed = DateTime.Now - progress.PspProcessingStartTime.Value;

                }
            }
        }

        private void SaveProgress(PrfPackingSAPProgress progress, IFreshProductionUoW uow, int? userID = null)
        {
            if (userID.HasValue)
            {
                progress.UsrUpdateID = userID.Value; // Al editar, guardamos UsrUpdateID
            }

            uow.FreshProductionRepository.SaveSAPProgress(progress);
        }

        private void SaveProgressError(PrfPackingSAPProgress progress, Exception ex, IFreshProductionUoW uow)
        {
            if (progress != null)
            {
                progress.PspLastError = ex.Message + "\n" + ex.StackTrace;
                progress.PspRetryCount++;
                uow.FreshProductionRepository.SaveSAPProgress(progress);
            }
        }

        #endregion

        #region SAP-Codigo Tabla Usuario en SAP

        private double newCodeTableUser()
        {
            double newCodeLine;
            SAP.Recordset oRecordset;

            oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
            oRecordset.DoQuery("Select MAX(CAST(CODE AS NUMERIC)) from [dbo].[@SYP_PALLETDET] ");

            if (oRecordset.Fields.Item(0).Value == 0)
            {
                newCodeLine = 1;
            }
            else
            {
                newCodeLine = oRecordset.Fields.Item(0).Value + 1;
            }


            return newCodeLine;

        }
        #endregion

        #region Packing - Actualizar estado subida a SAP
        public void PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfPackingUpdateStateSAP(PltID, KeyOrderProduction);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Packing -  Ocultar Parihuela
        public void PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int UsrUpdateID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfPackingParihuela_Hide(obj, UsrUpdateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageCreatePacking",
                        "updateWaitingChamber"
                        );
                }
            }
        }
        #endregion

        #region RE-Packing - Serach
        public List<PrfPackingCE> PrfREPackingSearch_S(PrfPackingFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfREPackingSearch_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        public List<PrfPackingCE> PrfPackingValidateSAP(int pltID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPackingValidateSAP(pltID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<PrfPackingDetailCE> SearchLotsUsed(PrfPackingCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.SearchLotsUsed(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region Actualizar OrdID en PrfPallet
        public void PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfPacking_UpdateOrd(OrdID, OrdIDOLD);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public PrfPackingCE PrfPacking_syncSap(PrfPackingCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfPacking_syncSap(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}

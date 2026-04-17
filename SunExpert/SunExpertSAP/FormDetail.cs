using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.SAP;
using SunExpert.Security.Domain;
using SunExpertSAP.ApiHelper;
using SunExpertSAP.Entities;
using SAP = SAPbobsCOM;

namespace SunExpertSAP
{
    public partial class FormDetail : Form
    {
        private string errorMesagge;
        public string KeyOrderProduction { get; set; }
        public CredentialSap creadentialSap { get; set; }
        private SAP.ProductionOrders oOrderFabrication;
        private PrfPackingCE _pd;
        private ResponseApi _token;
        private string apipackignDetail = "http://172.16.1.9:8184/api/Packing/GetOrderFabrication?";


        private string apipackingchangestatus = "http://172.16.1.9:8184/api/Packing/updatesapsami?";
        private string apipackingchangestatusBASE_URL = "http://172.16.1.9:8184/api/Packing/updatesapsami?";

        public FormDetail(PrfPackingCE pd, ResponseApi token)
        {
            InitializeComponent();
            _pd = pd;
            _token = token;
        }

        private void FormDetail_Load(object sender, EventArgs e)
        {
            // UwoOrderProductionID: UwoOrderProductionID, UssUserID: UssUserID, requestID: requestID
            btnLoad.Enabled = false;

            var userapi = JsonConvert.DeserializeObject<SecUser>(_token.user.ToString());

            //Task task = LoadDetailAsync(userapi.UsrID.ToString());

            if (string.IsNullOrEmpty(creadentialSap.userSAP) || string.IsNullOrEmpty(creadentialSap.passwordSAP))
            {
                MessageBox.Show("No Tiene crdenciales SAP");
                return;
            }

            LoadDetail(_pd.UwoOrderProductionID.Value);

        }

        private void LoadDetail(int UwoOrderProductionID)
        {
            try
            {
                var conect = -1;
                PrfPackingOrderFabricationCE obj = new PrfPackingOrderFabricationCE();
                /*Encrypter.Decrypt()*/

                if (SAPHelper.Company == null || !SAPHelper.Company.Connected)
                {
                    lblMessagge.Text = "Conectado con SAP Bo";
                    conect = SAPHelper.OpenConection(creadentialSap.userSAP, creadentialSap.passwordSAP);
                }
                else
                {
                    lblMessagge.Text = "Conexion SAP Sincronizada";
                    conect = 0;
                }


                SAP.Items oItem;



                if (conect != 0)
                {
                    throw new Exception("Error de conexión a SAP");
                }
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

                if (obj == null)
                {
                    MessageBox.Show("No se encontraron Detalles");
                    btnLoad.Enabled = true;
                    return;
                }

                txtProduct.Text = obj.ItemCode;
                txtClient.Text = _pd.UwoCustomerName;
                txtDescriptionProduct.Text = obj.ItemName;
                txtKilosFinishProduct.Text = _pd.PltGrossWeight.ToString();
                txtOrder.Text = _pd.OrdID.ToString();
                txtCastName.Text = obj.NormaReparto;

                dgvMaterialize.DataSource = obj.itemsDetail;
                dgvMaterialize.Columns[0].ReadOnly = true;
                dgvMaterialize.Columns[1].ReadOnly = true;
                dgvMaterialize.Columns[2].ReadOnly = true;
                dgvMaterialize.Columns[3].ReadOnly = true;
                dgvMaterialize.Columns[4].ReadOnly = true;
                dgvMaterialize.Columns[6].ReadOnly = true;
                dgvMaterialize.Columns[7].ReadOnly = true;
                dgvMaterialize.Columns[8].ReadOnly = true;

                for (int i = 1; i < obj.itemsDetail.Count; i++)
                {
                    dgvMaterialize.Rows[i].Cells[5].ReadOnly = true;
                }

                btnLoad.Enabled = true;
                //lblMessagge.Text = "";
                //SAPHelper.CloseConection();
            }
            catch (Exception ex)
            {
                //SAPHelper.CloseConection();
                MessageBox.Show(ex.Message);
                btnLoad.Enabled = true;
                return;
            }

        }

        private async Task LoadDetailAsync(string requestID)
        {
            //(SecApplicationUserCE)
            var userstring = _token.user.ToString();

            var user = JsonConvert.DeserializeObject<SecApplicationUserCE>(userstring);

            //lo dejo en 42 es la cuenta asociada a SAP
            apipackignDetail = apipackignDetail + $"UwoOrderProductionID={_pd.UwoOrderProductionID.ToString()}&";
            apipackignDetail = apipackignDetail + $"UssUserID={42.ToString()}&requestID={requestID}";

            //Instanciamos un objeto Reply
            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute
            oReply = await Consumer.Execute<PrfPackingOrderFabricationCE>(apipackignDetail, ApiHelper.methodHttp.POST, "", _token.token);
            //Poblamos el datagridview

            //cambios para obtener codigo desde este sistema



            var sd = (PrfPackingOrderFabricationCE)oReply.Data;

            if (sd == null)
            {
                MessageBox.Show("Ocurrio un Error");
                btnLoad.Enabled = true;
                return;
            }

            txtProduct.Text = sd.ItemCode;
            txtClient.Text = _pd.UwoCustomerName;
            txtDescriptionProduct.Text = sd.ItemName;
            txtKilosFinishProduct.Text = _pd.PltGrossWeight.ToString();
            txtOrder.Text = _pd.OrdID.ToString();
            txtCastName.Text = sd.NormaReparto;

            dgvMaterialize.DataSource = sd.itemsDetail;
            dgvMaterialize.Columns[0].ReadOnly = true;
            dgvMaterialize.Columns[1].ReadOnly = true;
            dgvMaterialize.Columns[2].ReadOnly = true;
            dgvMaterialize.Columns[3].ReadOnly = true;
            dgvMaterialize.Columns[4].ReadOnly = true;
            dgvMaterialize.Columns[6].ReadOnly = true;
            dgvMaterialize.Columns[7].ReadOnly = true;
            dgvMaterialize.Columns[8].ReadOnly = true;

            for (int i = 1; i < sd.itemsDetail.Count; i++)
            {
                dgvMaterialize.Rows[i].Cells[5].ReadOnly = true;
            }

            btnLoad.Enabled = true;
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            SecUserSAPCE userSAP = new SecUserSAPCE();
            PrfPackingSAP obj = new PrfPackingSAP();

            obj.PltID = _pd.PltID.ToString();
            obj.RcfID = _pd.RcfID.Value;
            obj.OrdID = _pd.OrdID.Value;
            obj.PltDate = _pd.PltDate.Value;
            obj.UwoOrderProductionID = _pd.UwoOrderProductionID.Value;
            obj.UwoMaterialListID = _pd.UwoMaterialListID;
            obj.UwoMaterialListNumberBoxes = _pd.UwoMaterialListNumberBoxes.Value;

            //obj.PltFruitxBoxe = _pd.PltFruitxBoxe.Value;
            obj.TypeCaliberName = _pd.TypeCaliberName;
            obj.TypeCultiveName = _pd.TypeCultiveName;
            obj.TypeQualityPalletName = _pd.TypeQualityPalletName;
            obj.VrtName = _pd.VrtName;


            //obj.CntPlaneada = Convert.ToDouble(_pd.PltGrossWeight.Value.ToString());
            obj.CntPlaneada = Convert.ToDouble(txtKilosFinishProduct.Text);
            //obj.CntPlaneadaStandar = Convert.ToDouble(dgvMaterialize.Rows[0].Cells[5].Value.ToString());
            obj.CntPlaneadaStandar = Convert.ToDouble(_pd.PltWeightNet.Value);

            obj.mWarehouse = "";

            obj.itemsDetail = (List<PrfPackingOrderFabricationDetailCE>)dgvMaterialize.DataSource;


            if (obj.itemsDetail.Count == 0)
            {
                MessageBox.Show("Ocurrio un Error");
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            if (obj.PltID.Length == 0 || obj.RcfID == 0 || obj.OrdID == 0 ||
                obj.UwoOrderProductionID == 0 || obj.UwoMaterialListID.Length == 0 ||
                obj.UwoMaterialListNumberBoxes == 0
                || obj.TypeCaliberName.Length == 0 || obj.TypeCultiveName.Length == 0 ||
                obj.TypeQualityPalletName.Length == 0 || obj.VrtName.Length == 0)
            {
                MessageBox.Show("Ocurrio un Error");
                this.DialogResult = DialogResult.Cancel;
                return;
            }


            if (this.creadentialSap == null)
            {
                MessageBox.Show("no ha registrado Credenciales de SAP");
                this.DialogResult = DialogResult.Cancel;
                return;
            }
            if (this.creadentialSap.userSAP == "" || this.creadentialSap.passwordSAP == "")
            {
                MessageBox.Show("no ha registrado Credenciales de SAP");
                this.DialogResult = DialogResult.Cancel;
                return;
            }
            var userapi = JsonConvert.DeserializeObject<SecUser>(_token.user.ToString());



            btnLoad.Enabled = false;

            //send obj methods load sap
            //userSAP.UssUserCode = "manager";
            //userSAP.UssPassword = "2BygXpSBXt/RFw80/KlVWQ==";

            userSAP.UssUserCode = this.creadentialSap.userSAP;
            userSAP.UssPassword = this.creadentialSap.passwordSAP;


            var answer = loadSAPbobs(obj, userSAP);


            if (!answer)
            {
                MessageBox.Show(errorMesagge, "Ocurrio un Error");
                MessageBox.Show(SAPHelper.ErrorMessage, "Error-" + SAPHelper.ErrorCode);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            MessageBox.Show("Se cargo Correctamente a SAP");
            this.DialogResult = DialogResult.OK;


            var css = await changeStatus(Convert.ToInt32(obj.PltID), KeyOrderProduction, userapi.UsrID);

            if (css)
            {
                MessageBox.Show("Se cambio su estado en SUNEXPERT");
                this.DialogResult = DialogResult.OK;
            }
        }

        private async Task<bool> changeStatus(int pltID, string KeyOrderProduction, int requestID)
        {
            apipackingchangestatus = "";
            //requestID
            apipackingchangestatus = apipackingchangestatusBASE_URL + $"pltID={pltID.ToString()}&";
            apipackingchangestatus = apipackingchangestatus + $"KeyOrderProduction={KeyOrderProduction}&requestID={requestID}";


            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute
            oReply = await Consumer.Execute<PrfPackingOrderFabricationCE>(apipackingchangestatus, ApiHelper.methodHttp.POST, "", _token.token);
            //Poblamos el datagridview

            if (oReply.Data != null)
            {

                return true;
            }
            return false;
        }

        private bool loadSAPbobs(PrfPackingSAP obj, SecUserSAPCE userSAP)
        {
            bool save = false;

            try
            {
                int retval = 0;
                int errcode = 0;
                string errmsg = "";

                int i;

                //var conect = SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                //var conect = SAPHelper.OpenConection(userSAP.UssUserCode, userSAP.UssPassword);
                var conect = -1;
                if (SAPHelper.Company == null || !SAPHelper.Company.Connected)
                {
                    lblMessagge.Text = "Subiendo Pallets a SAP Bo";
                    conect = SAPHelper.OpenConection(userSAP.UssUserCode, userSAP.UssPassword);
                }
                else
                {
                    lblMessagge.Text = "Subiendo Pallets a SAP Bo Sincronizado";
                    conect = 0;
                }

                SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                SAPbobsCOM.UserTable oUserTablePalletDetail;

                if (conect != 0)
                {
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
                    throw new Exception("Orden de producción vacia");
                }

                if (retval != 0)
                {
                    SAPHelper.Company.GetLastError(out errcode, out errmsg);
                    throw new Exception("Creando Orden" + errmsg);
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
                    throw new Exception("Actualizando Orden" + errmsg);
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
                    throw new Exception("Entrega de Componentes - " + errmsg);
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
                    throw new Exception("Terminacion Report" + errmsg);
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
                    throw new Exception("Actualizar Orden de Fabricacion Base - " + errmsg);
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
                //SAPHelper.Company.Disconnect();

                //SAPHelper.CloseConection();


                save = true;
                return save;

            }
            catch (Exception ex)
            {
                //SAPHelper.CloseConection();
                //SAPHelper.Company.Disconnect(); 
                errorMesagge = ex.Message;
                return save;
            }
        }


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
    }
}

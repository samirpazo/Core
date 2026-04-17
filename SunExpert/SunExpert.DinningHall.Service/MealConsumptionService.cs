
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf.parser;
using Microsoft.AspNet.SignalR.Client;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Security.Domain;
using SAP = SAPbobsCOM;

namespace SunExpert.DinningHall.Service
{
    public partial class DinningHallService
    {
        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        public MngNaturalPersonCE MngReserveGenPerson(string dtr)
        {
            MngNaturalPersonCE dta = new MngNaturalPersonCE();

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.DinningHallRepository.MngReserveGenPerson(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public void MngMealConsumptionMinus(MealConsumptionCE obj)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.DinningHallRepository.MngMealConsumptionMinus(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public MealConsumptionCE MealConsumptionConfirm(string document)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionConfirm(document);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter MealConsumptionGroupByPerson(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionGroupByPerson(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter MealConsumptionGroupByPersonByPayroll(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionGroupByPersonByPayroll(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter MealConsumptionPagination(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionPagination(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<MealConsumptionCE> MealConsumptionbByPerson(MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionbByPerson(mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public void DghMealConsumptionSaveMassive(List<MealConsumption> list)
        {


           
                try
                {

                    //uow.Add<MealConsumption>(list);
                    //uow.SaveChangesTransaction();
                    foreach (var item in list)
                    {
                        using (IDinningHallUoW uow = GetUoWInstance())
                        {
                            uow.Add(item);
                            uow.SaveChangesTransaction();
                        uow.Dispose();
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
           
        }
        public int DghMealConsumptionSave(MealConsumption obj, int usr)
        {


            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.McsID == 0)
                    {
                        obj.UsrCreateID = usr;
                        uow.Add<MealConsumption>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        obj.UsrUpdateID = usr;
                        uow.Attach<MealConsumption>(obj);
                        uow.SaveChangesTransaction();
                    }

                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("Send", "sds", uow.DinningHallRepository.MenuDailyListHigherNow());


                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.McsID;
        }

        public DataTableAdapter MealConsumptionGroupByPersonDetail(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionGroupByPersonDetail(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter ResevesDetail(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.ResevesDetail(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable ReservesDetailReport(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.ReservesDetailReport(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public MealConsumptionCE MealConsumptionByCostCenter(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionByCostCenter(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter MealConsumption_CheckLiquidation(DataTableRequest dt, MealConsumptionCE meal)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumption_CheckLiquidation(dt, meal);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #region Report
        public DataTable MealConsumptionGroupByPersonReport(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionGroupByPersonReport(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable MealConsumptionGroupByPersonReportDetail(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionGroupByPersonReportDetail(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        //Li
        public MealConsumptionCE MealConsumption_LiquidationSAP(MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumption_LiquidationSAP(mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void MealConsumptionSetStatusLiquidacion(MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.DinningHallRepository.MealConsumptionSetStatusLiquidacion(mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTable MealConsumptionByCostCenterReport(DataTableRequest dt, MealConsumptionCE mc)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.MealConsumptionByCostCenterReport(dt, mc);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter DghLiquidation_L(DataTableRequest dt)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.DinningHallRepository.DghLiquidation_L(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public void Liquidation_Remove(LiquidationCE dt)
        {

            using (IDinningHallUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.DinningHallRepository.Liquidation_Remove(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public bool loadSAP(MealConsumptionCE obj, SecUserSAPCE userSAP,
            string ComedorCardCodeSAP, string ComedorCardNameSAP, int ComedorContactPersonCodSAP
            , string period, string ctaEmpleados, string ctaObreros)
        {
            using (IDinningHallUoW uow = GetUoWInstance())
            {
                uow.BeginTransaction();
                obj.Period = period;


                MealConsumptionCE data = this.MealConsumption_LiquidationSAP(obj);
                if (data.liquidation != null) throw new Exception("EL PERIODO YA HA SIDO CARGADO");


                string comment = "";
                decimal total = 0;
                decimal discount = 0;
                foreach (var meal in data.listForMeals)
                {
                    total = total + (decimal)meal.PaymentLocal;
                    discount = discount + (decimal)meal.DiscountTotal;
                    comment = comment + meal.TypeMealText + ": " + meal.McsQuantity + " ";
                }

                obj.DiscountTotal = discount;
                obj.PaymentLocal = total;


                Liquidation lq = new Liquidation
                {
                    LqdBeginDate = obj.BeginDate,
                    LqdEndDate = obj.EndDate,
                    TypeLiquidation = obj.TypeWorker,
                    LqdGlosa = obj.Period,
                    LqdDiscountWorker = obj.DiscountTotal,
                    LqdTotal = obj.PaymentLocal
                };
                uow.Add<Liquidation>(lq);
                uow.SaveChanges();

                // LiquidationCE lq=  uow.DinningHallRepository.MealConsumptionSetOrderSAP(obj);


                SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                //  SAPHelper.Company.StartTransaction();
                try
                {
                    int lRetCode;
                    String sErrMsg;
                    int lErrCode;
                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
                    SAPbobsCOM.Documents oOrdendeCompraSAP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oDrafts);
                    oOrdendeCompraSAP.DocObjectCode = SAPbobsCOM.BoObjectTypes.oPurchaseOrders;
                    oOrdendeCompraSAP.DocType = SAPbobsCOM.BoDocumentTypes.dDocument_Service;
                    int serie, correlativo; DateTime now = DateTime.Now;
                    string periodo = now.ToString("yyyy-MM");
                    oRecordset.DoQuery("Select MAX(Series) from NNM1 WHERE SeriesName like 'OCP%' AND Indicator='" + periodo + "'");
                    serie = oRecordset.Fields.Item(0).Value;
                    oRecordset.DoQuery("Select NextNumber from NNM1 WHERE Series = " + serie.ToString());

                    correlativo = oRecordset.Fields.Item(0).Value;
                    oOrdendeCompraSAP.Series = serie;
                    oOrdendeCompraSAP.DocNum = correlativo;
                    oOrdendeCompraSAP.CardCode = ComedorCardCodeSAP;
                    oOrdendeCompraSAP.CardName = ComedorCardNameSAP;
                    oOrdendeCompraSAP.DocCurrency = "S/";
                    oOrdendeCompraSAP.TaxDate = now;
                    oOrdendeCompraSAP.DocDueDate = now;
                    oOrdendeCompraSAP.DocDate = now;
                    int count = 0;
                    DateTime begin = (DateTime)obj.BeginDate; DateTime end = (DateTime)obj.EndDate;
                    string cta = ctaEmpleados; string typeWorkerText = "Empleados";
                    if (obj.TypeWorker == 13) { cta = ctaObreros; typeWorkerText = "Obreros"; }
                    else if (obj.TypeWorker == 1) { typeWorkerText = "Sin Descuento"; }
                    else if (obj.TypeWorker == 2)
                    {
                        typeWorkerText = "Excepciones";
                    }
                    comment = comment + " P / PERSONAL " + typeWorkerText.ToUpper() + " " + period;
                    // if(data.listForCostCenter.Count>0) if(data.listForCostCenter[0].SAPOrderID!=null) throw new Exception("EL PERIODO YA HA SIDO CARGADO");

                    string comentDetail = "";
                    decimal totalNoIGVDetail = 0;
                    foreach (var i in data.listForCostCenter) totalNoIGVDetail = totalNoIGVDetail + (decimal)i.PaymentNoIGV;
                    decimal totalIGV = total / (decimal)1.105;

                    decimal diferentTotal = totalIGV - totalNoIGVDetail;

                    foreach (var i in data.listForCostCenter)
                    {
                        oOrdendeCompraSAP.Lines.SetCurrentLine(count);
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_CANTSER").Value = 1;
                        comentDetail = "";
                        foreach (var meal in data.listForMeals)
                            if (meal.MltID == 1)
                                comentDetail = (((int)i.QuantityBreakfast == 0) ? "" : "DESAYUNOS: " + ((int)i.QuantityBreakfast) + " ");
                            else if (meal.MltID == 2)
                                comentDetail = comentDetail + (((int)i.QuantityLunch == 0) ? "" : "ALMUERZOS: " + ((int)i.QuantityLunch) + " ");
                            else if (meal.MltID == 3)
                                comentDetail = comentDetail + (((int)i.QuantityDinner == 0) ? "" : "CENAS: " + ((int)i.QuantityDinner) + " ");
                            else
                                comentDetail = comentDetail + (((int)i.QuantityBreak == 0) ? "" : "REFRIGERIOS: " + ((int)i.QuantityBreak) + " ");
                        comentDetail = comentDetail + "- P/" + typeWorkerText.ToUpper() + " " + period.ToUpper();
                        oOrdendeCompraSAP.Lines.ItemDescription = comentDetail;
                        oOrdendeCompraSAP.Lines.AccountCode = cta;
                        oOrdendeCompraSAP.Lines.Currency = "S/";
                        oOrdendeCompraSAP.Lines.UnitPrice = (double)i.PaymentNoIGV;
                        oOrdendeCompraSAP.Lines.TaxCode = "IGV_RH26";
                        oOrdendeCompraSAP.Lines.CostingCode = i.CceID.ToString();
                        oOrdendeCompraSAP.Lines.CostingCode3 = i.TypeCostText;
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMCC").Value = i.CenterCostText;
                        oOrdendeCompraSAP.Lines.CostingCode2 = i.BslID.ToString();
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMLN").Value = i.BusinessLineText;
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_TIPOCTA").Value = i.TypeCostText;
                        oOrdendeCompraSAP.Lines.UserFields.Fields.Item("U_SYP_NOMTIPO").Value = i.TypeCostText;

                        count++;
                        oOrdendeCompraSAP.Lines.Add();
                    }
                    //oOrdendeCompraSAP.DocumentsOwner =(int) userSAP.UssWorkerID;
                    oOrdendeCompraSAP.Comments = comment;

                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_TPO_OP").Value = "01";
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_COMENTARIOS").Value = comment.ToUpper();
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SUN_LIQCOMEDOR").Value = lq.LqdID;
                    oOrdendeCompraSAP.UserFields.Fields.Item("U_SYP_TCOMPRA").Value = "01";
                    lRetCode = oOrdendeCompraSAP.Add();
                    if (lRetCode != 0)
                    {
                        SAPHelper.Company.GetLastError(out lErrCode, out sErrMsg);
                        throw new Exception(sErrMsg);
                    }
                    else
                    {
                        int OCServicio = Convert.ToInt32(SAPHelper.Company.GetNewObjectKey());
                        obj.SAPOrderID = (int)OCServicio;


                    }
                    //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_Commit);
                    SAPHelper.CloseConection();
                    uow.Commit();

                    return true;

                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_RollBack);
                    SAPHelper.CloseConection();
                    throw ex;
                }

            }
        }

        //public async Task<bool> loadSAPDEMO(MealConsumptionCE obj, SecUserSAPCE userSAP,
        //    string ComedorCardCodeSAP, string ComedorCardNameSAP, int ComedorContactPersonCodSAP
        //    , string period, string ctaEmpleados, string ctaObreros)
        //{
        //    using (IDinningHallUoW uow = GetUoWInstance())
        //    {
        //        uow.BeginTransaction();
        //        obj.Period = period;


        //        MealConsumptionCE data = this.MealConsumption_LiquidationSAP(obj);
        //        if (data.liquidation != null) throw new Exception("EL PERIODO YA HA SIDO CARGADO");


        //        string comment = "";
        //        decimal total = 0;
        //        decimal discount = 0;
        //        foreach (var meal in data.listForMeals)
        //        {
        //            total = total + (decimal)meal.PaymentLocal;
        //            discount = discount + (decimal)meal.DiscountTotal;
        //            comment = comment + meal.TypeMealText + ": " + meal.McsQuantity + " ";
        //        }

        //        obj.DiscountTotal = discount;
        //        obj.PaymentLocal = total;


        //        Liquidation lq = new Liquidation
        //        {
        //            LqdBeginDate = obj.BeginDate,
        //            LqdEndDate = obj.EndDate,
        //            TypeLiquidation = obj.TypeWorker,
        //            LqdGlosa = obj.Period,
        //            LqdDiscountWorker = obj.DiscountTotal,
        //            LqdTotal = obj.PaymentLocal
        //        };
        //        uow.Add<Liquidation>(lq);
        //        uow.SaveChanges();

        //        // LiquidationCE lq=  uow.DinningHallRepository.MealConsumptionSetOrderSAP(obj);

        //        var objLogin = new
        //        {
        //            CompanyDB = SAP_COMPANY,
        //            UserName = userSAP.UssUserCode,
        //            Password = Encrypter.Decrypt(userSAP.UssPassword)
        //        };

        //        string sessionID = "";

        //        var jsonContentLogin = new StringContent(JsonConvert.SerializeObject(objLogin), Encoding.UTF8, "application/json");

        //        using (var clientSap = new HttpClient(new HttpClientHandler
        //        {
        //            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        //        }))
        //        {

        //            var loginResponse = await clientSap.PostAsync($"{SAP_SERVER}/Login/Login", jsonContentLogin);
        //            if (!loginResponse.IsSuccessStatusCode)
        //            {
        //                string error = await loginResponse.Content.ReadAsStringAsync();
        //                throw new Exception("Error en la respuesta del login: " + error);
        //            }
        //            sessionID = await loginResponse.Content.ReadAsStringAsync();
        //        }


        //        try
        //        {
        //            int lRetCode;
        //            String sErrMsg;
        //            int lErrCode;


        //            dynamic oOrdendeCompraSAP = new ExpandoObject();
        //            oOrdendeCompraSAP.DocumentLines = new List<dynamic>();


        //            oOrdendeCompraSAP.DocObjectCode = "oPurchaseOrders";
        //            oOrdendeCompraSAP.DocType = "dDocument_Service";

        //            int serie, correlativo; DateTime now = DateTime.Now;
        //            string periodo = now.ToString("yyyy-MM");


        //            string indicator = "OCP" + periodo;

        //            serie = uow.DinningHallRepository.DghGetSerieSAP_OCP(indicator);


        //            //correlativo = oRecordset.Fields.Item(0).Value;
        //            correlativo = uow.DinningHallRepository.DghGetNextNumberSAP_OCP(serie);

        //            oOrdendeCompraSAP.Series = serie;
        //            oOrdendeCompraSAP.DocNum = correlativo;
        //            oOrdendeCompraSAP.CardCode = ComedorCardCodeSAP;
        //            oOrdendeCompraSAP.CardName = ComedorCardNameSAP;
        //            oOrdendeCompraSAP.DocCurrency = "S/";
        //            oOrdendeCompraSAP.TaxDate = now;
        //            oOrdendeCompraSAP.DocDueDate = now;
        //            oOrdendeCompraSAP.DocDate = now;
        //            int count = 0;
        //            DateTime begin = (DateTime)obj.BeginDate; DateTime end = (DateTime)obj.EndDate;
        //            string cta = ctaEmpleados; string typeWorkerText = "Empleados";
        //            if (obj.TypeWorker == 13) { cta = ctaObreros; typeWorkerText = "Obreros"; }
        //            else if (obj.TypeWorker == 1) { typeWorkerText = "Sin Descuento"; }
        //            else if (obj.TypeWorker == 2)
        //            {
        //                typeWorkerText = "Excepciones";
        //            }
        //            comment = comment + " P / PERSONAL " + typeWorkerText.ToUpper() + " " + period;
        //            // if(data.listForCostCenter.Count>0) if(data.listForCostCenter[0].SAPOrderID!=null) throw new Exception("EL PERIODO YA HA SIDO CARGADO");

        //            string comentDetail = "";
        //            decimal totalNoIGVDetail = 0;
        //            foreach (var i in data.listForCostCenter) totalNoIGVDetail = totalNoIGVDetail + (decimal)i.PaymentNoIGV;
        //            decimal totalIGV = total / (decimal)1.10;

        //            decimal diferentTotal = totalIGV - totalNoIGVDetail;

        //            foreach (var i in data.listForCostCenter)
        //            {

        //                dynamic Lines = new ExpandoObject();

        //                // asi era antes con sdk -> oOrdendeCompraSAP.Lines.SetCurrentLine(count); como seria en serviceLayes?..
        //                //Lines.SetCurrentLine(count);
        //                Lines.U_SYP_CANTSER = 1;
        //                comentDetail = "";
        //                foreach (var meal in data.listForMeals)
        //                    if (meal.MltID == 1)
        //                        comentDetail = (((int)i.QuantityBreakfast == 0) ? "" : "DESAYUNOS: " + ((int)i.QuantityBreakfast) + " ");
        //                    else if (meal.MltID == 2)
        //                        comentDetail = comentDetail + (((int)i.QuantityLunch == 0) ? "" : "ALMUERZOS: " + ((int)i.QuantityLunch) + " ");
        //                    else if (meal.MltID == 3)
        //                        comentDetail = comentDetail + (((int)i.QuantityDinner == 0) ? "" : "CENAS: " + ((int)i.QuantityDinner) + " ");
        //                    else
        //                        comentDetail = comentDetail + (((int)i.QuantityBreak == 0) ? "" : "REFRIGERIOS: " + ((int)i.QuantityBreak) + " ");
        //                comentDetail = comentDetail + "- P/" + typeWorkerText.ToUpper() + " " + period.ToUpper();


        //                Lines.ItemDescription = comentDetail; 
        //                Lines.AccountCode = cta;
        //                Lines.Currency = "S/";
        //                Lines.UnitPrice = (double)i.PaymentNoIGV;
        //                Lines.TaxCode = "IGV_RH";
        //                Lines.CostingCode = i.CceID.ToString();
        //                Lines.CostingCode3 = i.TypeCostText;
        //                Lines.U_SYP_NOMCC = i.CenterCostText;
        //                Lines.CostingCode2 = i.BslID.ToString();
        //                Lines.U_SYP_NOMLN = i.BusinessLineText;
        //                Lines.U_SYP_TIPOCTA = i.TypeCostText;
        //                Lines.U_SYP_NOMTIPO = i.TypeCostText;

        //                count++;
        //                oOrdendeCompraSAP.DocumentLines.Add(Lines);
        //            }

        //            oOrdendeCompraSAP.Comments = comment;

        //            oOrdendeCompraSAP.U_SYP_TPO_OP = "01";
        //            oOrdendeCompraSAP.U_SYP_COMENTARIOS = comment.ToUpper();
        //            oOrdendeCompraSAP.U_SUN_LIQCOMEDOR = lq.LqdID;
        //            oOrdendeCompraSAP.U_SYP_TCOMPRA = "01";
        //            //lRetCode = oOrdendeCompraSAP.Add();

        //            using (var clientSap = new HttpClient(new HttpClientHandler
        //            {
        //                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        //            }))
        //            {
        //                string apiUrl = $"{SAP_SERVER}/PurchaseOrders/PurchaseOrders";
        //                string jsonData = JsonConvert.SerializeObject(oOrdendeCompraSAP);
        //                var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
        //                var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

        //                clientSap.DefaultRequestHeaders.Add("Cookie", $"B1SESSION={sessionID}");
        //                HttpResponseMessage response = await clientSap.PostAsync(apiUrl, jsonContent);
        //                //HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
        //                string responseContent = await response.Content.ReadAsStringAsync();

        //                if (response.IsSuccessStatusCode)
        //                {
        //                    var sapResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
        //                    int docEntry = (int)sapResponse.DocEntry;
        //                    obj.SAPOrderID = docEntry;
        //                }
        //                else
        //                {
        //                    var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
        //                    string errorMessage = errorObj?.error?.message?.value ?? "Error desconocido en SAP.";
        //                    throw new Exception(errorMessage);
        //                }
        //            }

        //            uow.Commit();

        //            return true;

        //        }
        //        catch (Exception ex)
        //        {
        //            uow.Rollback();
        //            //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_RollBack);
        //            SAPHelper.CloseConection();
        //            throw ex;
        //        }

        //    }

        //}
        public async Task<bool> LoadSAPDEMOAsync(MealConsumptionCE obj, SecUserSAPCE userSAP,
        string ComedorCardCodeSAP, string ComedorCardNameSAP, int ComedorContactPersonCodSAP,
        string period, string ctaEmpleados, string ctaObreros)
            {
                using (IDinningHallUoW uow = GetUoWInstance())
                {
                    uow.BeginTransaction();
                    obj.Period = period;

                    MealConsumptionCE data = this.MealConsumption_LiquidationSAP(obj);
                    if (data.liquidation != null)
                        throw new Exception("EL PERIODO YA HA SIDO CARGADO");

                    string comment = "";
                    decimal total = 0;
                    decimal discount = 0;
                    foreach (var meal in data.listForMeals)
                    {
                        total += (decimal)meal.PaymentLocal;
                        discount += (decimal)meal.DiscountTotal;
                        comment += $"{meal.TypeMealText}: {meal.McsQuantity} ";
                    }

                    obj.DiscountTotal = discount;
                    obj.PaymentLocal = total;

                    Liquidation lq = new Liquidation
                    {
                        LqdBeginDate = obj.BeginDate,
                        LqdEndDate = obj.EndDate,
                        TypeLiquidation = obj.TypeWorker,
                        LqdGlosa = obj.Period,
                        LqdDiscountWorker = obj.DiscountTotal,
                        LqdTotal = obj.PaymentLocal
                    };
                    uow.Add<Liquidation>(lq);
                    uow.SaveChanges();

                    var objLogin = new
                    {
                        CompanyDB = SAP_COMPANY,
                        UserName = userSAP.UssUserCode,
                        Password = Encrypter.Decrypt(userSAP.UssPassword)
                    };

                    string sessionID = "";
                    var jsonContentLogin = new StringContent(JsonConvert.SerializeObject(objLogin), Encoding.UTF8, "application/json");

                    using (var clientSap = new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    }))
                    {
                        var loginResponse = await clientSap.PostAsync($"{SAP_SERVER}/Login/Login", jsonContentLogin);
                        if (!loginResponse.IsSuccessStatusCode)
                        {
                            string error = await loginResponse.Content.ReadAsStringAsync();
                            throw new Exception("Error en la respuesta del login: " + error);
                        }
                        sessionID = await loginResponse.Content.ReadAsStringAsync();
                    }

                    try
                    {
                        dynamic oOrdendeCompraSAP = new ExpandoObject();
                        oOrdendeCompraSAP.DocumentLines = new List<dynamic>();

                        oOrdendeCompraSAP.DocObjectCode = "oPurchaseOrders";
                        oOrdendeCompraSAP.DocType = "dDocument_Service";

                        DateTime now = DateTime.Now;
                        string periodo = now.ToString("yyyy-MM");
                        string indicator = "OCP" + periodo;

                        int serie, correlativo;                       
                        using (var tempUow = GetUoWInstance())
                        {
                            serie = tempUow.DinningHallRepository.DghGetSerieSAP_OCP(indicator);
                            correlativo = tempUow.DinningHallRepository.DghGetNextNumberSAP_OCP(serie);
                        }


                        oOrdendeCompraSAP.Series = serie;
                        oOrdendeCompraSAP.DocNum = correlativo;
                        oOrdendeCompraSAP.CardCode = ComedorCardCodeSAP;
                        oOrdendeCompraSAP.CardName = ComedorCardNameSAP;
                        oOrdendeCompraSAP.DocCurrency = "S/";
                        oOrdendeCompraSAP.TaxDate = now;
                        oOrdendeCompraSAP.DocDueDate = now;
                        oOrdendeCompraSAP.DocDate = now;

                        string cta = ctaEmpleados;
                        string typeWorkerText = "Empleados";
                        if (obj.TypeWorker == 13)
                        {
                            cta = ctaObreros;
                            typeWorkerText = "Obreros";
                        }
                        else if (obj.TypeWorker == 1)
                        {
                            typeWorkerText = "Sin Descuento";
                        }
                        else if (obj.TypeWorker == 2)
                        {
                            typeWorkerText = "Excepciones";
                        }
                        comment += $" P / PERSONAL {typeWorkerText.ToUpper()} {period}";

                        string comentDetail = "";
                        decimal totalNoIGVDetail = data.listForCostCenter.Sum(i => (decimal)i.PaymentNoIGV);
                        decimal totalIGV = total / 1.105m;
                        decimal diferentTotal = totalIGV - totalNoIGVDetail;

                        foreach (var i in data.listForCostCenter)
                        {
                            dynamic line = new ExpandoObject();
                            line.U_SYP_CANTSER = 1;

                            comentDetail = "";
                            foreach (var meal in data.listForMeals)
                            {
                                if (meal.MltID == 1 && i.QuantityBreakfast > 0)
                                    comentDetail += $"DESAYUNOS: {i.QuantityBreakfast} ";
                                else if (meal.MltID == 2 && i.QuantityLunch > 0)
                                    comentDetail += $"ALMUERZOS: {i.QuantityLunch} ";
                                else if (meal.MltID == 3 && i.QuantityDinner > 0)
                                    comentDetail += $"CENAS: {i.QuantityDinner} ";
                                else if (meal.MltID == 4 && i.QuantityBreak > 0)
                                    comentDetail += $"REFRIGERIOS: {i.QuantityBreak} ";
                            }                            
                        comentDetail = comentDetail + "- P/" + typeWorkerText.ToUpper() + " " + period.ToUpper();

                        comentDetail += $"- P/{typeWorkerText.ToUpper()} {period.ToUpper()}";

                            line.ItemDescription = comentDetail;
                            line.AccountCode = cta;
                            line.Currency = "S/";
                            line.UnitPrice = (double)i.PaymentNoIGV;
                            line.TaxCode = "IGV_RH26";
                            line.CostingCode = i.CceID.ToString();
                            line.CostingCode3 = i.TypeCostText;
                            line.U_SYP_NOMCC = i.CenterCostText;
                            line.CostingCode2 = i.BslID.ToString();
                            line.U_SYP_NOMLN = i.BusinessLineText;
                            line.U_SYP_TIPOCTA = i.TypeCostText;
                            line.U_SYP_NOMTIPO = i.TypeCostText;

                            oOrdendeCompraSAP.DocumentLines.Add(line);
                        }

                        oOrdendeCompraSAP.Comments = comment;
                        oOrdendeCompraSAP.U_SYP_TPO_OP = "01";
                        oOrdendeCompraSAP.U_SYP_COMENTARIOS = comment.ToUpper();
                        oOrdendeCompraSAP.U_SUN_LIQCOMEDOR = lq.LqdID;
                        oOrdendeCompraSAP.U_SYP_TCOMPRA = "01";

                        using (var clientSap = new HttpClient(new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                        }))
                        {
                            string apiUrl = $"{SAP_SERVER}/PurchaseOrders/PurchaseOrders";
                            string jsonData = JsonConvert.SerializeObject(oOrdendeCompraSAP);
                            var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                            //clientSap.DefaultRequestHeaders.Add("Cookie", $"B1SESSION={sessionID}");
                            var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                            HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                            string responseContent = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                var responseObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                                int docEntry = responseObj.DocEntry;
                                obj.SAPOrderID = docEntry;
                            }
                            else
                            {
                                //var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                                //string errorMessage = errorObj?.error?.message?.value ?? "Error desconocido en SAP.";
                                //throw new Exception(errorMessage);
                                var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                                throw new Exception(errorObj);

                        }
                        }

                        uow.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        uow.Rollback();
                        throw;
                    }
                }
            }

        #endregion
    }
}

using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SAP = SAPbobsCOM;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        //private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];
        public bool LoadSAPAlbaranSap(SecUserSAPCE userSAP, PrfAlbaranSapLotCE alb)
        {
            bool save = false;

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    List<PrfAlbaranCardCode> PrfAlbaranData = uow.FreshProductionRepository.PrfAlbaranExtracDataSap(alb);
                    if (PrfAlbaranData.Count == 0)
                    {
                        throw new Exception("El productor no existe en SAP");
                    }

                    //SAP.Recordset oRecordset;
                    string ListaPreciosActualizada = string.Empty;
                    string itemCodeF = "";
                    string itemCodeI = "";
                    string itemName = "";
                    string Serie = "";
                    string Correlative = "";
                    string[] guiaArray;
                    int NextCode = 0;
                    double totalKiloByCaliber = 0;
                    decimal totalKilosProcess = 0;
                    int retval;
                    int ErrCode;
                    string ErrMsg = "";
                    bool newLine = false;

                    uow.BeginTransaction();
                    //OBTENER EL PRECIO
                    PrfPriceLoadFilter pricefilter = new PrfPriceLoadFilter();
                    pricefilter.RcfID = alb.RcfID;
                    List<PrfPriceCE> prices = this.PrfAlbaran_LoadPrice(pricefilter);
                    if (prices.Count <= 0)
                    {
                        throw new Exception("Lista de precios no actualizada");
                    }
                    //OBTENER EL FIN DE PRECIO

                    if (alb.PrdCardCodeResponsable == null)
                    {
                        throw new Exception("No se ha especificado un responsable por cobrar, Consulte con asistente técnica");
                    }

                    if (alb.PrdCardNameResponsable == null)
                    {
                        throw new Exception("Nombre de Responsable por cobrar no puede ser nulo, Consulte con asistencia técnica");
                    }

                    if (alb.RcfNumberHarvestGuide == null)
                    {
                        throw new Exception("No se ha cargado Guia de Cosecha");
                    }




                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    SAPHelper.Company.StartTransaction();


                    SAPbobsCOM.Documents oEntradaOP;
                    //SAPbobsCOM.UserTable oUserTableInformacionKilogramosEntradaOP;//samir

                    //oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
                    //oRecordset = oCompany.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);

                    //OBTENEMOS TODOS LOS LOTES(Lotes programados en harvestschedule) QUE FORMAN ESE LOTE DE PRODUCCION
                    List<PrfLotReceptionFreshCE> listPrfLotReceptionFresh;
                    using (IFreshProductionUoW uow2 = GetUoWInstance())
                    {
                        //List<PrfLotReceptionFreshCE> listPrfLotReceptionFresh = uow2.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);
                        listPrfLotReceptionFresh = uow2.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);
                    }





                    //OBTENER LOS CODIGOS PARA EL ITEMCODEF, ITEMCODEI, ITEMNAME
                    //itemCodeF = "F01101"; //alb.TypeCultive.ToString() + alb.TypeCrop.ToString() + alb.VrtID.ToString();
                    itemCodeF = "F" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();
                    itemCodeI = "I" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();
                    itemName = alb.TypeCultiveName.ToUpper() + " " + alb.TypeCropName.ToUpper() + " " + alb.VrtName.ToUpper();
                    //FIN DE OBTENER LOS CODIGOS

                    //SOBRE LA GUIA DE REMISION
                    guiaArray = alb.RcfNumberHarvestGuide.Split('-');
                    if (guiaArray.Length > 0)
                    {
                        Serie = guiaArray[0];
                        Correlative = guiaArray[1];
                    }

                    if (Serie.Length == 0)
                    {
                        Serie = "000";
                    }
                    if (Correlative.Length == 0)
                    {
                        Correlative = "0000";
                    }
                    if (Serie.Length > 3)
                    {
                        throw new Exception("La serie no puede ser mayor a 3 digitos");
                    }
                    //FIN SOBRE LA GUIA DE COSECHA

                    //OBTENER DATOS DE LA EMPRESA SUNSHINE
                    PrfCompanyCE company;
                    using (IFreshProductionUoW uow3 = GetUoWInstance())
                    {
                        company = uow3.FreshProductionRepository.PrfCompany_GetCompany();
                    }
                    //FIN OBTENER DATOS


                    //RECORRER LOS LOTES QUE PROGRAMARON EN EL LOTE DE RECEPCION
                    foreach (var item in listPrfLotReceptionFresh)
                    {
                        //decimal percentage = ((decimal)(item.FrmQuantityReal / item.TotalJabas));
                        //decimal weightCaliber = (decimal)(alb.LdhWeightExportable * percentage / item.FrmQuantityReal);

                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            //oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oInventoryGenEntry);
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oInventoryGenEntry);
                        }
                        else
                        {
                            //oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oPurchaseDeliveryNotes);
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oPurchaseDeliveryNotes);
                            oEntradaOP.CardCode = alb.PrdCardCodeResponsable;
                            oEntradaOP.CardName = alb.PrdCardNameResponsable;
                        }


                        oEntradaOP.DocDate = (DateTime)item.RcfDateReception;

                        oEntradaOP.UserFields.Fields.Item("U_SUN_REQID").Value = alb.AlsID; //verificar
                        oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = "09"; //verificar
                        oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = Serie;
                        oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = Correlative;
                        oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = item.FrmQuantityReal;
                        oEntradaOP.UserFields.Fields.Item("U_SYP_PESORECEP").Value = Math.Round((double)(item.WpbWeightNetTotal), 2);
                        oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = "F"; //verificar
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = alb.FagID.ToString(); // aqui otra vez exploto
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = alb.ZonName;
                        oEntradaOP.NumAtCard = "09-" + Serie + "-" + Correlative; //verificar
                        oEntradaOP.JournalMemo = "09-" + Serie + "-" + Correlative; //verificar
                        oEntradaOP.UserFields.Fields.Item("U_SUN_LOTERECEPCIONID").Value = alb.RcfID.ToString();
                        oEntradaOP.UserFields.Fields.Item("U_SUN_ORIGENSUNEXPERT").Value = "2";
                        //oUserTableInformacionKilogramosEntradaOP = SAPHelper.Company.UserTables.Item("SYP_INFKGOP");//solicitud de jorge

                        //OBTENEMOS TODOS LAS CATEGORIAS DE PAGO (GRANDE, MEDIANO...)

                        //List<PrfAlbaranCaliberCE> listCategoryPayment = uow.FreshProductionRepository.PrfAlbaranCaliber_S(filterPaymentCagory);
                        List<TasPaymentCategoryCE> listCategoryPayment;
                        using (IFreshProductionUoW uow4 = GetUoWInstance())
                        {
                            listCategoryPayment = uow4.FreshProductionRepository.PrfAlbaran_GetSizeByCrop(alb.TypeCultive);
                        }

                        foreach (var item2 in listCategoryPayment)
                        {
                            PrfAlbaranFilter filterPaymentCagory = new PrfAlbaranFilter();
                            filterPaymentCagory.RcfID = alb.RcfID;
                            filterPaymentCagory.CtgID = item2.CtgID;
                            filterPaymentCagory.TypeCultive = alb.TypeCultive;
                            List<PrfAlbaranCaliberSapCE> listCaliber;
                            using (IFreshProductionUoW uow5 = GetUoWInstance())
                            {
                                listCaliber = uow5.FreshProductionRepository.PrfAlbaranCaliberSap_S(filterPaymentCagory);
                            }

                            foreach (var cal in listCaliber)
                            {
                                if (cal.ClsQuantityKg > 0 && cal.CtgID == item2.CtgID)
                                {
                                    NextCode = this.NextCodeTableUser();
                                    /*solicitud de jorge
                                   oUserTableInformacionKilogramosEntradaOP.Code = NextCode.ToString();
                                   oUserTableInformacionKilogramosEntradaOP.Name = NextCode.ToString();
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_LOTEPRODUC").Value = alb.RcfID.ToString(); //verificar lote de produccion
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_LOTERECEP").Value = alb.RcfID.ToString(); //verificar lote de recepcion
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_PRODUCTOR").Value = alb.PrdCardNameResponsable;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDTD").Value = "3";
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDSD").Value = Serie;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDCD").Value = Correlative;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_CCALIBRE").Value = cal.CtgDescription;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SUN_PROCEDENCIA").Value = "SUNEXPERT";
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_CALIBRE").Value = cal.TypeCaliberName;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_KILOS").Value = Math.Round((double)(cal.ClbQuantityKg), 6);
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_FECHA").Value = item.RcfDateReception;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = alb.FagID.ToString();
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_JABAS").Value = item.FrmQuantityReal;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_CULTIVO").Value = alb.TypeCultiveName;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_TIPOCULT").Value = alb.TypeCropName;
                                   oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_VARIEDAD").Value = alb.VrtName;

                                   oUserTableInformacionKilogramosEntradaOP.Add();*/

                                    totalKiloByCaliber += (double)cal.ClsQuantityKg;
                                }
                            }

                            if (totalKiloByCaliber > 0)
                            {
                                if (newLine)
                                {
                                    oEntradaOP.Lines.Add();
                                }

                                oEntradaOP.Lines.ItemCode = itemCodeF;
                                oEntradaOP.Lines.ItemDescription = itemName;

                                //VERIFICAR QUE PRECIO TOMAR
                                if (prices.Count == 1 && prices[0].CtgID == null)
                                {
                                    foreach (var price in prices)
                                    {
                                        if (price.CtgID == null)
                                        {
                                            oEntradaOP.Lines.UnitPrice = (double)(price.CfpAmount);
                                            oEntradaOP.Lines.Currency = price.TypeCurrencyName;
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var price in prices)
                                    {
                                        if (price.CtgID == item2.CtgID)
                                        {
                                            oEntradaOP.Lines.UnitPrice = (double)(price.CfpAmount);
                                            oEntradaOP.Lines.Currency = price.TypeCurrencyName;
                                        }
                                    }
                                }
                                //FIN DE VERIFICAR QUE PRECIO TOMAR


                                oEntradaOP.Lines.Quantity = Math.Round((double)(totalKiloByCaliber), 6);

                                //if (item2.CtgDescription == "GRANDE")
                                //{
                                //    item2.CtgDescription = "Primera";
                                //}
                                //if (item2.CtgDescription == "MEDIANO")
                                //{
                                //    item2.CtgDescription = "Segunda";
                                //}
                                //if (item2.CtgDescription == "PEQUEÑO")
                                //{
                                //    item2.CtgDescription = "Tercera";
                                //}

                                //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = item2.CtgDescription;
                                oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CCALIBRE").Value = item2.CtgDescription.ToString();
                                oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_REQCOMENTARIO").Value = "SUNEXPERT";

                                if (alb.PrsDocumentNumber != company.CpyDocument)
                                {
                                    if (alb.AlbIgv == 1)
                                    {
                                        oEntradaOP.Lines.TaxCode = "IGV";
                                    }
                                    else
                                    {
                                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                                    }
                                }

                                oEntradaOP.Lines.WarehouseCode = "08"; //verificar
                                newLine = true;

                                //itemCodeF = "F01101";// alb.TypeCultive.ToString() + alb.TypeCrop.ToString() + alb.VrtID.ToString();
                                itemCodeF = "F" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();

                                //itemName = "I01101";// alb.TypeCultiveName + alb.TypeCropName + alb.VrtName;
                                itemName = alb.TypeCultiveName.ToUpper() + " " + alb.TypeCropName.ToUpper() + " " + alb.VrtName.ToUpper();
                            }

                            totalKiloByCaliber = 0;


                            //FIN DE 

                        }
                        totalKiloByCaliber = 0;



                        //PARA DESCARTE PROCESO
                        if (alb.LdhDiscartTotal > 0)
                        {
                            if (newLine)
                            {
                                oEntradaOP.Lines.Add();
                            }

                            oEntradaOP.Lines.BatchNumbers.BatchNumber = "F" + alb.RcfID.ToString(); // getCodigoLoteIQF()
                            oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(Convert.ToDouble(alb.LdhDiscartTotal), 6);
                            oEntradaOP.Lines.ItemCode = itemCodeI;
                            oEntradaOP.Lines.ItemDescription = itemName;
                            oEntradaOP.Lines.TaxCode = "EXE_IGV";
                            // OBTENER EL PRECIO
                            //foreach (var price in prices)
                            //{
                            //    if (price.CtgID == null)
                            //    {
                            //        oEntradaOP.Lines.UnitPrice = (double)(price.CfpAmountDiscard);
                            //        oEntradaOP.Lines.Currency = price.TypeCurrencyName;
                            //    }
                            //}
                            oEntradaOP.Lines.UnitPrice = (double)(prices[0].CfpAmountDiscard);
                            oEntradaOP.Lines.Currency = prices[0].TypeCurrencyName;

                            //PrfPriceLoadFilter pricefilter2 = new PrfPriceLoadFilter();
                            //pricefilter2.RcfID = alb.RcfID;
                            //pricefilter2.IsDiscart = 1;
                            //List<PrfPriceCE> prices2 = this.PrfAlbaran_LoadPrice(pricefilter2);
                            //if (prices2.Count <= 0)
                            //{
                            //    throw new Exception("Lista de precios no actualizada");
                            //}


                            oEntradaOP.Lines.Quantity = Math.Round(Convert.ToDouble(alb.LdhDiscartTotal), 6);
                            //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = blCalidad.Listar(BusinessEntity.BECalidad.Area.Recepcion, "05").Nombre
                            //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "Proceso";
                            oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CCALIBRE").Value = "PROCESO";
                            oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_REQCOMENTARIO").Value = "SUNEXPERT";

                            oEntradaOP.Lines.WarehouseCode = "25";

                        }
                        //FIN DE OBTENER TODOS LAS CATEGORIAS DE PAGO







                        //DESCARTE
                        //if (alb.LdhDiscartTotal > 0)
                        //{
                        //    NextCode = this.NextCodeTableUser();
                        //    oUserTableInformacionKilogramosEntradaOP.Code = NextCode.ToString();
                        //    oUserTableInformacionKilogramosEntradaOP.Name = NextCode.ToString();
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDTD").Value = "09";
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDSD").Value = Serie;
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_MDCD").Value = Correlative;
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_CALIBRE").Value = "Descarte";
                        //    oUserTableInformacionKilogramosEntradaOP.UserFields.Fields.Item("U_SYP_KILOS").Value = Math.Round((double)(alb.LdhDiscartTotal * percentage), 2);
                        //    oUserTableInformacionKilogramosEntradaOP.Add();
                        //}

                        //decimal totalKiloDiscart = 0;
                        //totalKiloDiscart += (decimal)(alb.LdhDiscartTotal * percentage);
                        //if(totalKiloDiscart > 0)
                        //{
                        //    if (newLine)
                        //    {
                        //        oEntradaOP.Lines.Add();
                        //    }
                        //    oEntradaOP.Lines.ItemCode = itemCodeF;
                        //    oEntradaOP.Lines.ItemDescription = itemName;
                        //    oEntradaOP.Lines.UnitPrice = 0.001;
                        //    oEntradaOP.Lines.Quantity = Math.Round(Convert.ToDouble(totalKiloDiscart), 2);
                        //    //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "Descarte";
                        //    oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "Proceso";
                        //    if (alb.PrsDocumentNumber != company.CpyDocument)
                        //    {
                        //        if (alb.AlbIgv == 1)
                        //        {
                        //            oEntradaOP.Lines.TaxCode = "IGV";
                        //        }
                        //        else
                        //        {
                        //            oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        //        }
                        //    }
                        //    oEntradaOP.Lines.WarehouseCode = "25";
                        //}

                        if (alb.PrsDocumentNumber != company.CpyDocument)
                        {

                            oEntradaOP.DocCurrency = prices[0].TypeCurrencyName;
                        }

                        retval = oEntradaOP.Add();

                        if (retval != 0)
                        {
                            SAPHelper.Company.GetLastError(out ErrCode, out ErrMsg);
                            throw new Exception(ErrCode + " " + ErrMsg);
                        }

                        oEntradaOP = null;
                        newLine = false;
                        totalKiloByCaliber = 0;
                        totalKilosProcess = 0;
                        //FIN DE DESCARTE
                    }
                    //FIN DE RECORRER








                    SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    SAPHelper.Company.Disconnect();


                    save = true;
                    return true;


                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    SAPHelper.CloseConection();
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    if (save == true)
                    {
                        PrfAlbaranSap obj = new PrfAlbaranSap();
                        obj.AlsID = alb.AlsID;
                        obj.SAP = 2;

                        this.PrfAlbaranSap_I(obj);
                    }

                }
            }



        }
        public async Task<bool> LoadSAPAlbaranServiceLayer(SecUserSAPCE userSAP, PrfAlbaranSapLotCE alb)
        {
            bool save = false;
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
                    List<PrfAlbaranCardCode> PrfAlbaranData = uow.FreshProductionRepository.PrfAlbaranExtracDataSap(alb);
                    if (PrfAlbaranData.Count == 0)
                    {
                        throw new Exception("El productor no existe en SAP");
                    }
                    //SAP.Recordset oRecordset;
                    string ListaPreciosActualizada = string.Empty;
                    string itemCodeF = "";
                    string itemCodeI = "";
                    string itemName = "";
                    string Serie = "";
                    string Correlative = "";
                    string[] guiaArray;
                    int NextCode = 0;
                    double totalKiloByCaliber = 0;
                    decimal totalKilosProcess = 0;
                    int retval;
                    int ErrCode;
                    string ErrMsg = "";
                    bool newLine = false;
                    //uow.BeginTransaction();
                    //OBTENER EL PRECIO
                    PrfPriceLoadFilter pricefilter = new PrfPriceLoadFilter();
                    pricefilter.RcfID = alb.RcfID;
                    List<PrfPriceCE> prices = this.PrfAlbaran_LoadPrice(pricefilter);
                    if (prices.Count <= 0)
                    {
                        throw new Exception("Lista de precios no actualizada");
                    }
                    //OBTENER EL FIN DE PRECIO
                    if (alb.PrdCardCodeResponsable == null)
                    {
                        throw new Exception("No se ha especificado un responsable por cobrar, Consulte con asistente técnica");
                    }
                    if (alb.PrdCardNameResponsable == null)
                    {
                        throw new Exception("Nombre de Responsable por cobrar no puede ser nulo, Consulte con asistencia técnica");
                    }
                    if (alb.RcfNumberHarvestGuide == null)
                    {
                        throw new Exception("No se ha cargado Guia de Cosecha");
                    }
                    if (alb.AlbID == 0 && alb.AlsID == 0)
                    {
                        throw new Exception("No se ha guardado en Albaran");
                    }

                    List<PrfLotReceptionFreshCE> listPrfLotReceptionFresh;
                    using (IFreshProductionUoW uow2 = GetUoWInstance())
                    {
                        //List<PrfLotReceptionFreshCE> listPrfLotReceptionFresh = uow2.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);
                        listPrfLotReceptionFresh = uow2.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);
                    }

                    //OBTENER LOS CODIGOS PARA EL ITEMCODEF, ITEMCODEI, ITEMNAME
                    //itemCodeF = "F01101"; //alb.TypeCultive.ToString() + alb.TypeCrop.ToString() + alb.VrtID.ToString();
                    itemCodeF = "F" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();
                    itemCodeI = "I" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();
                    itemName = alb.TypeCultiveName.ToUpper() + " " + alb.TypeCropName.ToUpper() + " " + alb.VrtName.ToUpper();
                    //FIN DE OBTENER LOS CODIGOS

                    //SOBRE LA GUIA DE REMISION
                    guiaArray = alb.RcfNumberHarvestGuide.Split('-');
                    if (guiaArray.Length > 0)
                    {
                        Serie = guiaArray[0];
                        Correlative = guiaArray[1];
                    }

                    if (Serie.Length == 0)
                    {
                        Serie = "000";
                    }
                    if (Correlative.Length == 0)
                    {
                        Correlative = "0000";
                    }
                    if (Serie.Length > 3)
                    {
                        throw new Exception("La serie no puede ser mayor a 3 digitos");
                    }
                    //FIN SOBRE LA GUIA DE COSECHA

                    //OBTENER DATOS DE LA EMPRESA SUNSHINE
                    PrfCompanyCE company;
                    using (IFreshProductionUoW uow3 = GetUoWInstance())
                    {
                        company = uow3.FreshProductionRepository.PrfCompany_GetCompany();
                    }

                    string Url = "";

                    foreach (var item in listPrfLotReceptionFresh)
                    {
                        // Crear el objeto principal
                        dynamic oEntradaOP = new System.Dynamic.ExpandoObject();

                        // Configurar URL y propiedades básicas
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            Url = $"{SAP_SERVER}/InventoryGenEntries/InventoryGenEntries?sessionID={sessionID}";
                        }
                        else
                        {
                            Url = $"{SAP_SERVER}/PurchaseDeliveryNotes/PurchaseDeliveryNotesAlb?sessionID={sessionID}";
                            oEntradaOP.CardCode = alb.PrdCardCodeResponsable;
                            oEntradaOP.CardName = alb.PrdCardNameResponsable;
                        }

                        // Configurar propiedades del encabezado
                        oEntradaOP.DocDate = (DateTime)item.RcfDateReception;

                        if (alb.AlbID == 0)
                        {
                            oEntradaOP.U_SUN_REQID = alb.AlsID;
                        }
                        else
                        {
                            oEntradaOP.U_SUN_REQID = alb.AlbID;
                        }

                        oEntradaOP.U_SYP_MDTO = "09";
                        oEntradaOP.U_SYP_MDSO = Serie;
                        oEntradaOP.U_SYP_MDCO = Correlative;
                        oEntradaOP.U_SYP_NROJABAS = item.FrmQuantityReal;
                        oEntradaOP.U_SYP_PESORECEP = Math.Round((double)(item.WpbWeightNetTotal), 2);
                        oEntradaOP.U_SYP_PROCEDENCIA = "F";
                        oEntradaOP.U_SYP_FUNDO = alb.FagID.ToString();
                        oEntradaOP.U_SYP_LOCALIDAD = alb.ZonName;
                        oEntradaOP.NumAtCard = "09-" + Serie + "-" + Correlative;
                        oEntradaOP.JournalMemo = "09-" + Serie + "-" + Correlative;
                        oEntradaOP.U_SUN_LOTERECEPCIONID = alb.RcfID.ToString();
                        oEntradaOP.U_SUN_ORIGENSUNEXPERT = "2";

                        // Crear lista para DocumentLines
                        var documentLines = new List<dynamic>();

                        // Procesar categorías de pago y calibres
                        List<TasPaymentCategoryCE> listCategoryPayment;
                        using (IFreshProductionUoW uow4 = GetUoWInstance())
                        {
                            listCategoryPayment = uow4.FreshProductionRepository.PrfAlbaran_GetSizeByCrop(alb.TypeCultive);
                        }

                        foreach (var item2 in listCategoryPayment)
                        {
                            PrfAlbaranFilter filterPaymentCagory = new PrfAlbaranFilter();
                            filterPaymentCagory.RcfID = alb.RcfID;
                            filterPaymentCagory.CtgID = item2.CtgID;
                            filterPaymentCagory.TypeCultive = alb.TypeCultive;

                            List<PrfAlbaranCaliberCE> listCaliber;
                            using (IFreshProductionUoW uow5 = GetUoWInstance())
                            {
                                listCaliber = uow5.FreshProductionRepository.PrfAlbaranCaliber_S_SAP(filterPaymentCagory);
                            }

                            foreach (var cal in listCaliber)
                            {
                                if (cal.ClbQuantityKg > 0 && cal.CtgID == item2.CtgID)
                                {
                                    //NextCode = this.NextCodeTableUser();
                                    totalKiloByCaliber += (double)cal.ClbQuantityKg;
                                }
                            }

                            if (totalKiloByCaliber > 0)
                            {
                                dynamic documentLine = new ExpandoObject();

                                documentLine.ItemCode = itemCodeF;
                                documentLine.ItemDescription = itemName;

                                if (prices.Count == 1 && prices[0].CtgID == null)
                                {
                                    foreach (var price in prices)
                                    {
                                        if (price.CtgID == null)
                                        {
                                            documentLine.UnitPrice = (double)(price.CfpAmount);
                                            documentLine.Currency = price.TypeCurrencyName;
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var price in prices)
                                    {
                                        if (price.CtgID == item2.CtgID)
                                        {
                                            documentLine.UnitPrice = (double)(price.CfpAmount);
                                            documentLine.Currency = price.TypeCurrencyName;
                                        }
                                    }
                                }

                                documentLine.Quantity = Math.Round((double)(totalKiloByCaliber), 6);
                                documentLine.U_SYP_CCALIBRE = item2.CtgDescription.ToString();
                                documentLine.U_SYP_REQCOMENTARIO = "SUNEXPERT";

                                if (alb.PrsDocumentNumber != company.CpyDocument)
                                {
                                    documentLine.TaxCode = alb.AlbIgv == 1 ? "IGV" : "EXE_IGV";
                                }

                                documentLine.WarehouseCode = "08";

                                documentLines.Add(documentLine);

                                itemCodeF = "F" + alb.TypeCultiveHelper.ToString() + alb.TypeCropHelper.ToString() + alb.VrtHelper.ToString();
                                itemName = alb.TypeCultiveName.ToUpper() + " " + alb.TypeCropName.ToUpper() + " " + alb.VrtName.ToUpper();
                            }

                            totalKiloByCaliber = 0;
                        }

                        // Procesar descartes
                        if (alb.LdhDiscartTotal > 0)
                        {
                            dynamic discardLine = new ExpandoObject();

                            discardLine.BatchNumbers = new List<dynamic>();

                            // Agregar BatchNumber como lista
                            discardLine.BatchNumbers.Add(new
                            {
                                BatchNumber = "F" + alb.RcfID.ToString(),
                                Quantity = Math.Round(Convert.ToDouble(alb.LdhDiscartTotal), 6)
                            });

                            discardLine.ItemCode = itemCodeI;
                            discardLine.ItemDescription = itemName;
                            discardLine.TaxCode = "EXE_IGV";

                            discardLine.UnitPrice = (double)(prices[0].CfpAmountDiscard);
                            discardLine.Currency = prices[0].TypeCurrencyName;

                            discardLine.Quantity = Math.Round(Convert.ToDouble(alb.LdhDiscartTotal), 6);
                            discardLine.U_SYP_CCALIBRE = "PROCESO";
                            discardLine.U_SYP_REQCOMENTARIO = "SUNEXPERT";
                            discardLine.WarehouseCode = "25";

                            documentLines.Add(discardLine);
                        }

                        // Asignar las líneas al objeto principal
                        oEntradaOP.DocumentLines = documentLines;

                        // Configurar moneda si es necesario
                        if (alb.PrsDocumentNumber != company.CpyDocument && prices.Count > 0)
                        {
                            oEntradaOP.DocCurrency = prices[0].TypeCurrencyName;
                        }

                        // Enviar al API SAP
                        using (var handler = new HttpClientHandler())
                        {
                            handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                            using (HttpClient client_sap = new HttpClient(handler))
                            {
                                client_sap.DefaultRequestHeaders.Add("Accept", "application/json");
                                var jsonContent = JsonConvert.SerializeObject(oEntradaOP, Formatting.Indented);
                                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                                HttpResponseMessage response = await client_sap.PostAsync(Url, content);
                                string responseData = await response.Content.ReadAsStringAsync();
                                if (response.IsSuccessStatusCode)
                                {
                                    retval = 0;
                                }
                                else
                                {
                                    //var errorObj = JsonConvert.DeserializeObject<dynamic>(responseData);
                                    throw new Exception(responseData);
                                }
                            }
                        }

                        // Reiniciar variables para la siguiente iteración
                        newLine = false;
                        totalKiloByCaliber = 0;
                        totalKilosProcess = 0;
                    }

                    save = true;


                    PrfAlbaranSap obj = new PrfAlbaranSap();
                    obj.AlsID = alb.AlsID;
                    obj.SAP = 2;
                    obj.RcfID = alb.RcfID;

                    this.PrfAlbaranSap_I(obj);

                    //actualizar estado
                    //var alba = new PrfAlbaran()
                    //{
                    //    AlbID = alb.AlbID,
                    //    RcfID = alb.RcfID,
                    //};
                    //uow.FreshProductionRepository.PrfAlbaran_verifSap(alba);


                    return save;

                }
                catch (Exception e)
                {
                    throw new Exception("Error al cargar el albarán en SAP: " + e.Message);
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
        public DataTableAdapter PrfAlbaranSap_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfAlbaranSap_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public PrfAlbaranSap PrfAlbaranSap_I(PrfAlbaranSap obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AlsID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfAlbaranSap>(obj);
                        
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfAlbaranSap>(obj);
                    }

                    uow.SaveChangesTransaction();
                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public PrfAlbaranSapCE PrfAlbaranSap_S(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaranSap_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<PrfAlbaranCaliberSapCE> PrfAlbaranCaliberSap_S(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaranCaliberSap_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public PrfAlbaranSap PrfAlbaranSapAnulate_U(PrfAlbaranSap obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AlsID != 0 && obj.RcfID != 0)
                    {
                        uow.FreshProductionRepository.PrfAlbaranSapAnulate_U(obj);
                    }
                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTable PrfAlbaranSap_R(DataTableRequest dr)
        {

            DataTable list = new DataTable();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfAlbaranSap_R(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public PrfAlbaranSapCE PrfAlbaranSap_verifSap(PrfAlbaranSap obj)
        {
            PrfAlbaranSapCE alb = new PrfAlbaranSapCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    alb = uow.FreshProductionRepository.PrfAlbaranSap_verifSap(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return alb;
        }
    }
}

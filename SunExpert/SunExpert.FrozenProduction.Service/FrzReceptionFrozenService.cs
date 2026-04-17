using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Encrypt;
using SunExpert.Framework.Enum;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Dynamic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SAP = SAPbobsCOM;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        #region Subida a SAP

        public bool LoadSapNew(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (alb.RcfWeightGuide == 0)
                    {
                        throw new Exception("El peso guia debe ser mayor a 0");
                    }
                    if (alb.RfsWeigth == 0 && alb.RfsWeightBolilloc == 0)
                    {
                        throw new Exception("El peso neto o bolilla deben ser mayor a 0");
                    }

                    string ListaPreciosActualizada = string.Empty;
                    SAPbobsCOM.Documents oEntradaOP;
                    Double pesoEntradaOP = 0.0;
                    int retval;

                    string mp = "";
                    mp = "I" + alb.TypeCultiveHelper + alb.TypeCropHelper + alb.VrtHelper.ToString();

                    uow.BeginTransaction();

                    //**************OBTENER LOS PRECIOS DE SUNEXPERT**************************//
                    FrzPriceLoadFilter pricefilter = new FrzPriceLoadFilter();
                    pricefilter.RcfID = alb.RcfID;
                    List<FrzPriceCE> prices = this.FrzRecepcionFrozen_LoadPrice(pricefilter);
                    if (prices.Count <= 0)
                    {
                        throw new Exception("Lista de precios no actualizada");
                    }
                    //***********************************************************************//

                    //**************VALIDACIONES ANTES DE SUBIR*****************************//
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
                    //***********************************************************************//

                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    SAPHelper.Company.StartTransaction();


                    //OBTENER DATOS DE LA EMPRESA SUNSHINE
                    PrfCompanyCE company;
                    using (IFrozenProductionUoW uow2 = GetUoWInstance())
                    {
                        company = uow2.FrozenProductionRepository.PrfCompany_GetCompany();
                    }
                    //FIN OBTENER DATOS

                    //Si el origen es de calibrado o de proceso, no tiene fundo asociado, y se realiza una entrada normal
                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                        oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                        oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                    }
                    else
                    {
                        //Si existe un fundo, puede ser de sunshine, en este caso es una entrada normal
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                            oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                            oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                        }
                        else // En caso contrario es una compra
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseDeliveryNotes);
                            oEntradaOP.CardCode = alb.PrdCardCodeResponsable;
                            oEntradaOP.CardName = alb.PrdCardNameResponsable;
                            oEntradaOP.DocCurrency = prices[0].TypeCurrencyName;///////////////////////////////

                            //'Fernando 09-08-2010
                            oEntradaOP.NumAtCard = "09-" + alb.Serie + "-" + alb.Issue;
                        }
                    }
                    //fin del origen


                    oEntradaOP.DocDate = alb.DateDocument;
                    oEntradaOP.UserFields.Fields.Item("U_SUN_REQID").Value = alb.RcfID; //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SUN_LOTERECEPCIONID").Value = alb.RcfID.ToString(); //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SUN_ORIGENSUNEXPERT").Value = "1"; //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = "09";

                    if (alb.Serie.Length == 0)
                    {
                        throw new Exception("Ingrese número de serie");
                    }
                    else
                    {
                        if (alb.Serie.Length > 4)
                        {
                            throw new Exception("Serie no permitida, Ingrese número menor a 5 dígitos");
                        }
                    }

                    //se considero innecesario por que el calculo se realiza en el front
                    //if (alb.WeightGuiaCheck == 1)
                    //{
                    //    pesoEntradaOP = (double)alb.RcfWeightGuide;
                    //}
                    //else
                    //{
                    //    pesoEntradaOP = (double)alb.RfsWeigth;
                    //} 

                    string code = this.GenerateNumberLot();
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = alb.Serie;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = alb.Issue;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = alb.AmountJabasWeigh;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = "I";

                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = "---";
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = "---";
                    }
                    else
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = alb.FltID.ToString();
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = alb.ZonName;
                    }
                    pesoEntradaOP = (double)alb.RfsWeigth;

                    double discart = (double)alb.RfsWeightDiscart;
                    double bolillo = (double)alb.RfsWeightBolilloc;
                    double _DevolutionByPay = (double)alb.RfsWeightDevolutionByPay;


                    if (pesoEntradaOP > 0)
                    {

                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Convert.ToDouble(pesoEntradaOP);
                        oEntradaOP.Lines.ItemCode = mp;
                        oEntradaOP.Lines.ItemDescription = alb.TypeCultiveName + " " + alb.TypeCropName + " " + alb.VrtName;

                        //Si es fundo propio siempre subira a SAP en soles, si el precio de la lista es en dolares, tenemos que multiplicar el precio por el tipo de cambio
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            double TypeChange = 1;
                            if (prices[0].TypeCurrencyName == "US$")
                            {
                                oRecordset.DoQuery("select Rate from ORTT where RateDate = convert(datetime, '" + alb.DateDocument.ToString("yyyy-MM-dd") + "') and currency = 'US$'");
                                TypeChange = oRecordset.Fields.Item(0).Value;
                            }

                            oEntradaOP.Lines.UnitPrice = Convert.ToDouble(prices[0].CfpAmount) * TypeChange;
                        }
                        else
                        {
                            oEntradaOP.Lines.UnitPrice = Convert.ToDouble(prices[0].CfpAmount);
                        }

                        oEntradaOP.Lines.Quantity = Convert.ToDouble(pesoEntradaOP);

                        if (alb.TypeOrigin != 5 || alb.TypeOrigin != 6)
                        {
                            if (alb.IgvCheck == 1)
                            {
                                oEntradaOP.Lines.TaxCode = "IGV";
                            }
                            else
                            {
                                oEntradaOP.Lines.TaxCode = "EXE_IGV";
                            }
                        }

                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_NRO_JABAS").Value = Convert.ToInt32(alb.AmountJabasWeigh);
                        //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_DIF_PESO").Value = Convert.ToDouble(alb.RcfWeightGuide) - Convert.ToDouble(alb.WbbNetWeight);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "02";


                        if (discart > 0 || bolillo > 0 || (_DevolutionByPay > 0 && alb.RfsDevolutionByPay == 1))
                        {
                            oEntradaOP.Lines.Add();
                        }
                    }


                    if (discart > 0)
                    {

                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        oEntradaOP.Lines.ItemCode = mp;
                        oEntradaOP.Lines.UnitPrice = (double)prices[0].CfpAmountDiscard;
                        oEntradaOP.Lines.Quantity = Math.Round(discart, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "20";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(discart, 2);
                        if (bolillo > 0 || (_DevolutionByPay > 0 && alb.RfsDevolutionByPay == 1))
                        {
                            oEntradaOP.Lines.Add();
                        }
                    }

                    if (bolillo > 0)
                    {
                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        oEntradaOP.Lines.ItemCode = mp + "-2";
                        oEntradaOP.Lines.UnitPrice = (double)prices[0].CfpAmountBolillo;
                        oEntradaOP.Lines.Quantity = Math.Round(bolillo, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "02";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(bolillo, 2);
                        if (_DevolutionByPay > 0 && alb.RfsDevolutionByPay == 1)
                        {
                            oEntradaOP.Lines.Add();
                        }
                    }

                    if (_DevolutionByPay > 0 && alb.RfsDevolutionByPay == 1)
                    {
                        if (prices[0].CfpAmountDevolution <= 0)
                        {
                            throw new Exception("Lista de precio para Devolucion no tiene");
                        }
                        //var price = prices.Find(x => x.CtgID == itemCaliber.CtgID);

                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        oEntradaOP.Lines.ItemCode = mp;
                        oEntradaOP.Lines.UnitPrice = (double)prices[0].CfpAmountDevolution;
                        oEntradaOP.Lines.Quantity = Math.Round(_DevolutionByPay, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "DEVOLUCION";
                        oEntradaOP.Lines.WarehouseCode = "02";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(_DevolutionByPay, 2);

                    }

                    int ErrCode;
                    string ErrMsg;
                    retval = oEntradaOP.Add();

                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out ErrCode, out ErrMsg);
                        throw new Exception(ErrCode + " " + ErrMsg);
                    }
                    else
                    {
                        FrzReceptionFrozenUploadSap up = new FrzReceptionFrozenUploadSap();
                        up.RcfID = alb.RcfID;
                        up.RfsDocumentDate = alb.DateDocument;
                        //up.TypeDocument = alb.DateDocument;
                        up.RfsSerie = alb.Serie;
                        up.RfsIssue = alb.Issue;
                        up.RfsIgv = (byte)(alb.IgvCheck == null ? 0 : 1);


                    }



                    SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    SAPHelper.Company.Disconnect();

                    FrzReceptionFrozenUploadSapCE dat = new FrzReceptionFrozenUploadSapCE();
                    dat.RcfID = alb.RcfID;

                    this.FrzReceptionFrozenSap_SaveUploadSap(dat);

                    return true;

                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    SAPHelper.CloseConection();
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return true;
        }
        public bool LoadSap(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (alb.RcfWeightGuide == 0)
                    {
                        throw new Exception("El peso guia debe ser mayor a 0");
                    }
                    if (alb.RfsWeigth == 0 && alb.RfsWeightBolilloc == 0)
                    {
                        throw new Exception("El peso neto o bolilla deben ser mayor a 0");
                    }

                    string ListaPreciosActualizada = string.Empty;
                    SAPbobsCOM.Documents oEntradaOP;
                    Double pesoEntradaOP = 0.0;
                    int retval;

                    string mp = "";
                    mp = "I" + alb.TypeCultiveHelper + alb.TypeCropHelper + alb.VrtHelper.ToString();

                    uow.BeginTransaction();

                    //**************OBTENER LOS PRECIOS DE SUNEXPERT**************************//
                    FrzPriceLoadFilter pricefilter = new FrzPriceLoadFilter();
                    pricefilter.RcfID = alb.RcfID;
                    List<FrzPriceCE> prices = this.FrzRecepcionFrozen_LoadPrice(pricefilter);
                    if (prices.Count <= 0)
                    {
                        throw new Exception("Lista de precios no actualizada");
                    }
                    //***********************************************************************//

                    //**************VALIDACIONES ANTES DE SUBIR*****************************//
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
                    //***********************************************************************//

                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

                    SAP.Recordset oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    SAPHelper.Company.StartTransaction();


                    //OBTENER DATOS DE LA EMPRESA SUNSHINE
                    PrfCompanyCE company;
                    using (IFrozenProductionUoW uow2 = GetUoWInstance())
                    {
                        company = uow2.FrozenProductionRepository.PrfCompany_GetCompany();
                    }
                    //FIN OBTENER DATOS

                    //Si el origen es de calibrado o de proceso, no tiene fundo asociado, y se realiza una entrada normal
                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                        oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                        oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                    }
                    else
                    {
                        //Si existe un fundo, puede ser de sunshine, en este caso es una entrada normal
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                            oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                            oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                        }
                        else // En caso contrario es una compra
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseDeliveryNotes);
                            oEntradaOP.CardCode = alb.PrdCardCodeResponsable;
                            oEntradaOP.CardName = alb.PrdCardNameResponsable;
                            oEntradaOP.DocCurrency = prices[0].TypeCurrencyName;///////////////////////////////

                            //'Fernando 09-08-2010
                            oEntradaOP.NumAtCard = "09-" + alb.Serie + "-" + alb.Issue;
                        }
                    }
                    //fin del origen


                    oEntradaOP.DocDate = alb.DateDocument;
                    oEntradaOP.UserFields.Fields.Item("U_SUN_REQID").Value = alb.RcfID; //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SUN_LOTERECEPCIONID").Value = alb.RcfID.ToString(); //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SUN_ORIGENSUNEXPERT").Value = "1"; //verificar
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = "09";

                    if (alb.Serie.Length == 0)
                    {
                        throw new Exception("Ingrese número de serie");
                    }
                    else
                    {
                        if (alb.Serie.Length > 4)
                        {
                            throw new Exception("Serie no permitida, Ingrese número menor a 5 dígitos");
                        }
                    }

                    //se considero innecesario por que el calculo se realiza en el front
                    //if (alb.WeightGuiaCheck == 1)
                    //{
                    //    pesoEntradaOP = (double)alb.RcfWeightGuide;
                    //}
                    //else
                    //{
                    //    pesoEntradaOP = (double)alb.RfsWeigth;
                    //} 

                    string code = this.GenerateNumberLot();
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = alb.Serie;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = alb.Issue;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = alb.AmountJabasWeigh;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = "I";

                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = "---";
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = "---";
                    }
                    else
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = alb.FltID.ToString();
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = alb.ZonName;
                    }
                    pesoEntradaOP = (double)alb.RfsWeigth;

                    double discart = (double)alb.RfsWeightDiscart;
                    double bolillo = (double)alb.RfsWeightBolilloc;
                    if (pesoEntradaOP > 0)
                    {

                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Convert.ToDouble(pesoEntradaOP);
                        oEntradaOP.Lines.ItemCode = mp;
                        oEntradaOP.Lines.ItemDescription = alb.TypeCultiveName + " " + alb.TypeCropName + " " + alb.VrtName;

                        //Si es fundo propio siempre subira a SAP en soles, si el precio de la lista es en dolares, tenemos que multiplicar el precio por el tipo de cambio
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            double TypeChange = 1;
                            if (prices[0].TypeCurrencyName == "US$")
                            {
                                oRecordset.DoQuery("select Rate from ORTT where RateDate = convert(datetime, '" + alb.DateDocument.ToString("yyyy-MM-dd") + "') and currency = 'US$'");
                                TypeChange = oRecordset.Fields.Item(0).Value;
                            }

                            oEntradaOP.Lines.UnitPrice = Convert.ToDouble(prices[0].CfpAmount) * TypeChange;
                        }
                        else
                        {
                            oEntradaOP.Lines.UnitPrice = Convert.ToDouble(prices[0].CfpAmount);
                        }

                        oEntradaOP.Lines.Quantity = Convert.ToDouble(pesoEntradaOP);

                        if (alb.TypeOrigin != 5 || alb.TypeOrigin != 6)
                        {
                            if (alb.IgvCheck == 1)
                            {
                                oEntradaOP.Lines.TaxCode = "IGV";
                            }
                            else
                            {
                                oEntradaOP.Lines.TaxCode = "EXE_IGV";
                            }
                        }

                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_NRO_JABAS").Value = Convert.ToInt32(alb.AmountJabasWeigh);
                        //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_DIF_PESO").Value = Convert.ToDouble(alb.RcfWeightGuide) - Convert.ToDouble(alb.WbbNetWeight);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "02";


                        if (discart > 0 || bolillo > 0)
                        {
                            oEntradaOP.Lines.Add();
                        }
                    }


                    if (discart > 0)
                    {

                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        oEntradaOP.Lines.ItemCode = mp;
                        oEntradaOP.Lines.UnitPrice = (double)prices[0].CfpAmountDiscard;
                        oEntradaOP.Lines.Quantity = Math.Round(discart, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "20";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(discart, 2);
                        if (bolillo > 0)
                        {
                            oEntradaOP.Lines.Add();
                        }
                    }

                    if (bolillo > 0)
                    {
                        oEntradaOP.Lines.TaxCode = "EXE_IGV";
                        oEntradaOP.Lines.ItemCode = mp + "-2";
                        oEntradaOP.Lines.UnitPrice = (double)prices[0].CfpAmountBolillo;
                        oEntradaOP.Lines.Quantity = Math.Round(bolillo, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";
                        oEntradaOP.Lines.WarehouseCode = "02";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = code;
                        oEntradaOP.Lines.BatchNumbers.Quantity = Math.Round(bolillo, 2);
                    }

                    int ErrCode;
                    string ErrMsg;
                    retval = oEntradaOP.Add();

                    if (retval != 0)
                    {
                        SAPHelper.Company.GetLastError(out ErrCode, out ErrMsg);
                        throw new Exception(ErrCode + " " + ErrMsg);
                    }
                    else
                    {
                        FrzReceptionFrozenUploadSap up = new FrzReceptionFrozenUploadSap();
                        up.RcfID = alb.RcfID;
                        up.RfsDocumentDate = alb.DateDocument;
                        //up.TypeDocument = alb.DateDocument;
                        up.RfsSerie = alb.Serie;
                        up.RfsIssue = alb.Issue;
                        up.RfsIgv = (byte)(alb.IgvCheck == null ? 0 : 1);


                    }



                    SAPHelper.Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    SAPHelper.Company.Disconnect();

                    FrzReceptionFrozenUploadSapCE dat = new FrzReceptionFrozenUploadSapCE();
                    dat.RcfID = alb.RcfID;

                    this.FrzReceptionFrozenSap_SaveUploadSap(dat);

                    return true;

                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    SAPHelper.CloseConection();
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return true;
        }
        #endregion

        public async Task<bool> LoadSapDemo(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                userSAP.UssUserCode,
                Encrypter.Decrypt(userSAP.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (alb.RcfWeightGuide == 0)
                    {
                        throw new Exception("El peso guia debe ser mayor a 0");
                    }
                    if (alb.RfsWeigth == 0 && alb.RfsWeightBolilloc == 0 && alb.RfsWeightDiscart == 0)
                    {
                        throw new Exception("El peso neto o bolilla deben ser mayor a 0");
                    }

                    string ListaPreciosActualizada = string.Empty;
                    Double pesoEntradaOP = 0.0;

                    string mp = "";
                    mp = "I" + alb.TypeCultiveHelper + alb.TypeCropHelper + alb.VrtHelper.ToString();

                    uow.BeginTransaction();

                    //**************OBTENER LOS PRECIOS DE SUNEXPERT**************************//
                    FrzPriceLoadFilter pricefilter = new FrzPriceLoadFilter();
                    pricefilter.RcfID = alb.RcfID;
                    List<FrzPriceCE> prices = this.FrzRecepcionFrozen_LoadPrice(pricefilter);
                    if (prices.Count <= 0)
                    {
                        throw new Exception("Lista de precios no actualizada");
                    }
                    //***********************************************************************//

                    //**************VALIDACIONES ANTES DE SUBIR*****************************//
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
                    //***********************************************************************//

                    //OBTENER DATOS DE LA EMPRESA SUNSHINE
                    PrfCompanyCE company;
                    using (IFrozenProductionUoW uow2 = GetUoWInstance())
                    {
                        company = uow2.FrozenProductionRepository.PrfCompany_GetCompany();
                    }
                    //FIN OBTENER DATOS

                    dynamic oEntradaOP = new ExpandoObject();
                    oEntradaOP.DocumentLines = new List<dynamic>();

                    string type;

                    //Si el origen es de calibrado o de proceso, no tiene fundo asociado, y se realiza una entrada normal
                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                        oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                        type = "InventoryGenEntries";
                    }
                    else
                    {
                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            oEntradaOP.Comments = "09-" + alb.Serie + "-" + alb.Issue;
                            oEntradaOP.JournalMemo = "09-" + alb.Serie + "-" + alb.Issue;
                            type = "InventoryGenEntries";
                        }
                        else
                        {
                            oEntradaOP.CardCode = alb.PrdCardCodeResponsable;
                            oEntradaOP.CardName = alb.PrdCardNameResponsable;
                            oEntradaOP.DocCurrency = prices[0].TypeCurrencyName;
                            oEntradaOP.NumAtCard = "09-" + alb.Serie + "-" + alb.Issue;
                            type = "PurchaseDeliveryNotes";
                        }
                    }

                    oEntradaOP.DocDate = alb.DateDocument;
                    oEntradaOP.U_SUN_REQID = alb.RcfID;
                    oEntradaOP.U_SUN_LOTERECEPCIONID = alb.RcfID.ToString();
                    oEntradaOP.U_SUN_ORIGENSUNEXPERT = "1";
                    oEntradaOP.U_SYP_MDTO = "09";

                    if (alb.Serie.Length == 0)
                    {
                        throw new Exception("Ingrese número de serie");
                    }
                    else if (alb.Serie.Length > 4)
                    {
                        throw new Exception("Serie no permitida, Ingrese número menor a 5 dígitos");
                    }

                    string code = this.GenerateNumberLot();
                    oEntradaOP.U_SYP_MDSO = alb.Serie;
                    oEntradaOP.U_SYP_MDCO = alb.Issue;
                    oEntradaOP.U_SYP_NROJABAS = alb.AmountJabasWeigh;
                    oEntradaOP.U_SYP_PROCEDENCIA = "I";

                    if (alb.TypeOrigin == 5 || alb.TypeOrigin == 6)
                    {
                        oEntradaOP.U_SYP_FUNDO = "---";
                        oEntradaOP.U_SYP_LOCALIDAD = "---";
                    }
                    else
                    {
                        oEntradaOP.U_SYP_FUNDO = alb.FltID.ToString();
                        oEntradaOP.U_SYP_LOCALIDAD = alb.ZonName;
                    }

                    pesoEntradaOP = (double)alb.RfsWeigth;
                    double discart = (double)alb.RfsWeightDiscart;
                    double bolillo = (double)alb.RfsWeightBolilloc;
                    double _DevolutionByPay = (double)alb.RfsWeightDevolutionByPay;

                    // Línea principal (peso entrada)
                    if (pesoEntradaOP > 0)
                    {
                        dynamic linea = new ExpandoObject();
                        linea.BatchNumbers = new List<dynamic>();
                        linea.BatchNumbers.Add(new
                        {
                            BatchNumber = code,
                            Quantity = Convert.ToDouble(pesoEntradaOP)
                        });

                        linea.ItemCode = mp;
                        linea.ItemDescription = alb.TypeCultiveName + " " + alb.TypeCropName + " " + alb.VrtName;

                        if (alb.PrsDocumentNumber == company.CpyDocument)
                        {
                            double TypeChange = 1;
                            if (prices[0].TypeCurrencyName == "US$")
                            {
                                // Obtener el tipo de cambio
                                FrzTypeChange dataTypeChange = uow.FrozenProductionRepository.FrzGetTypeChange(alb.DateDocument);
                                TypeChange = Convert.ToDouble(dataTypeChange.Rate);
                            }
                            linea.UnitPrice = Convert.ToDouble(prices[0].CfpAmount) * TypeChange;
                        }
                        else
                        {
                            linea.UnitPrice = Convert.ToDouble(prices[0].CfpAmount);
                        }

                        linea.Quantity = Convert.ToDouble(pesoEntradaOP);

                        if (alb.TypeOrigin != 5 && alb.TypeOrigin != 6)
                        {
                            linea.TaxCode = (alb.IgvCheck == 1) ? "IGV" : "EXE_IGV";
                        }

                        linea.U_SYP_NRO_JABAS = Convert.ToInt32(alb.AmountJabasWeigh);
                        linea.U_SYP_CALIDAD = "";
                        linea.WarehouseCode = "02";

                        oEntradaOP.DocumentLines.Add(linea);
                    }

                    // Línea de descarte
                    if (discart > 0)
                    {
                        dynamic lineaDiscart = new ExpandoObject();
                        lineaDiscart.BatchNumbers = new List<dynamic>();
                        lineaDiscart.BatchNumbers.Add(new
                        {
                            BatchNumber = code,
                            Quantity = Math.Round(discart, 2)
                        });

                        lineaDiscart.TaxCode = "EXE_IGV";
                        lineaDiscart.ItemCode = mp;
                        lineaDiscart.UnitPrice = (double)prices[0].CfpAmountDiscard;
                        lineaDiscart.Quantity = Math.Round(discart, 2);
                        lineaDiscart.U_SYP_CALIDAD = "";
                        lineaDiscart.WarehouseCode = "20";

                        oEntradaOP.DocumentLines.Add(lineaDiscart);
                    }

                    // Línea de bolillo
                    if (bolillo > 0)
                    {
                        dynamic lineaBolillo = new ExpandoObject();
                        lineaBolillo.BatchNumbers = new List<dynamic>();
                        lineaBolillo.BatchNumbers.Add(new
                        {
                            BatchNumber = code,
                            Quantity = Math.Round(bolillo, 2)
                        });

                        lineaBolillo.TaxCode = "EXE_IGV";
                        lineaBolillo.ItemCode = mp + "-2";
                        lineaBolillo.UnitPrice = (double)prices[0].CfpAmountBolillo;
                        lineaBolillo.Quantity = Math.Round(bolillo, 2);
                        lineaBolillo.U_SYP_CALIDAD = "";
                        lineaBolillo.WarehouseCode = "02";

                        oEntradaOP.DocumentLines.Add(lineaBolillo);
                    }


                    // Línea de devolución por pago (nueva funcionalidad)
                    if (_DevolutionByPay > 0 && alb.RfsDevolutionByPay == 1)
                    {
                        if (prices[0].CfpAmountDevolution <= 0)
                        {
                            throw new Exception("Lista de precio para Devolucion no tiene valor");
                        }

                        dynamic lineaDevolucion = new ExpandoObject();
                        lineaDevolucion.BatchNumbers = new List<dynamic>();
                        lineaDevolucion.BatchNumbers.Add(new
                        {
                            BatchNumber = code,
                            Quantity = Math.Round(_DevolutionByPay, 2)
                        });

                        lineaDevolucion.TaxCode = "EXE_IGV";
                        lineaDevolucion.ItemCode = mp;
                        lineaDevolucion.UnitPrice = (double)prices[0].CfpAmountDevolution;
                        lineaDevolucion.Quantity = Math.Round(_DevolutionByPay, 2);
                        lineaDevolucion.U_SYP_CALIDAD = "DEVOLUCION";
                        lineaDevolucion.WarehouseCode = "02";

                        oEntradaOP.DocumentLines.Add(lineaDevolucion);
                    }

                    bool respuesta;

                    dynamic oEntradaOP2 = new ExpandoObject();

                    if (type == "PurchaseDeliveryNotes")
                    {
                        //respuesta = await TransmitSapDataAsync(oEntradaOP, sessionID);

                        try
                        {
                            using (var clientSap = new HttpClient(new HttpClientHandler
                            {
                                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                            }))
                            {
                                string apiUrl = $"{SAP_SERVER}/PurchaseDeliveryNotes/PurchaseDeliveryNotes";
                                string jsonData = JsonConvert.SerializeObject(oEntradaOP);
                                var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                                var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                                HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                                string responseContent = await response.Content.ReadAsStringAsync();

                                if (response.IsSuccessStatusCode)
                                {
                                    oEntradaOP2 = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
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
                    }
                    else
                    {
                        //respuesta = await TransmitSapDataAsyncInventory(oEntradaOP, sessionID);

                        try
                        {
                            using (var clientSap = new HttpClient(new HttpClientHandler
                            {
                                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                            }))
                            {
                                string apiUrl = $"{SAP_SERVER}/InventoryGenEntries/InventoryGenEntries";
                                string jsonData = JsonConvert.SerializeObject(oEntradaOP);
                                var jsonContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                                var requestUrl = $"{apiUrl}?sessionID={Uri.EscapeDataString(sessionID)}";

                                HttpResponseMessage response = await clientSap.PostAsync(requestUrl, jsonContent);
                                string responseContent = await response.Content.ReadAsStringAsync();

                                if (response.IsSuccessStatusCode)
                                {
                                    oEntradaOP2 = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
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
                    }

                    FrzReceptionFrozenUploadSapCE dat = new FrzReceptionFrozenUploadSapCE();
                    dat.RcfID = alb.RcfID;
                    dat.DocEntry = (int)oEntradaOP2.DocEntry;
                    dat.DocNum = (int)oEntradaOP2.DocNum;
                    dat.TypeEntryDocumentSap = type;

                    this.FrzReceptionFrozenSap_SaveUploadSap(dat);

                    return true;
                }
                catch (Exception ex)
                {
                    uow.Rollback();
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

        #region updateStatusSap
        public void FrzReceptionFrozenSap_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                uow.FrozenProductionRepository.FrzReceptionFrozenSap_SaveUploadSap(obj);
                uow.SaveChangesTransaction();
            }

        }
        #endregion

        public async Task<bool> CancelPurchaseDeliveryNotesDemo(SecUserSAPCE userSAP, int? DocEntry)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                userSAP.UssUserCode,
                Encrypter.Decrypt(userSAP.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            try
            {
                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string apiUrl = $"{SAP_SERVER}/PurchaseDeliveryNotes/PurchaseDeliveryNotesCancel?DocEntry={DocEntry}&sessionID={sessionID}";

                    HttpResponseMessage response = await clientSap.PostAsync(apiUrl, new StringContent(""));
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        //oEntradaOP2 = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                    }
                    else
                    {
                        var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        throw new Exception(errorObj);
                    }
                }

                return true;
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

        public async Task<bool> CancelInventoryGenEntriesDemo(SecUserSAPCE userSAP, int? DocEntry)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                userSAP.UssUserCode,
                Encrypter.Decrypt(userSAP.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            try
            {
                using (var clientSap = new HttpClient(new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                }))
                {
                    string apiUrl = $"{SAP_SERVER}/InventoryGenEntries/InventoryGenEntriesCancel?DocEntry={DocEntry}&sessionID={sessionID}";

                    HttpResponseMessage response = await clientSap.PostAsync(apiUrl, new StringContent(""));
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        //oEntradaOP2 = JsonConvert.DeserializeObject<ExpandoObject>(responseContent);
                    }
                    else
                    {
                        var errorObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        throw new Exception(errorObj);
                    }
                }

                return true;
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


        #region Obtener los precios de SunExpert
        public List<FrzPriceCE> FrzRecepcionFrozen_LoadPrice(FrzPriceLoadFilter filter)
        {
            using (IFrozenProductionUoW uow2 = GetUoWInstance())
            {
                try
                {
                    return uow2.FrozenProductionRepository.FrzReceptionFrozen_LoadPrice(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Crear el numero de lote
        public string GenerateNumberLot()
        {
            string codegeneral;
            string hour;
            if (DateTime.Now.ToString().Length == 1)
            {
                hour = "0" + DateTime.Now.Hour;
            }
            else
            {
                hour = DateTime.Now.Hour.ToString();
            }

            var date = new DateTime();
            string code = date.DayOfYear.ToString() + hour;
            string cap = "";
            string str = "";
            int num;

            if (cap == "")
            {
                num = 1;
                str = "0" + num.ToString();
            }
            else
            {
                num = Convert.ToInt32(cap);
                if (num.ToString().Length == 2)
                {
                    str = cap;
                }
                if (num.ToString().Length == 1)
                {
                    num = num + 1;
                    str = "0" + num.ToString();
                }
            }
            return codegeneral = code + str;
        }
        #endregion


        #region Obtener la lista de precios para subida a SAP
        public List<FrzReceptionFrozenPriceSapCE> FrzReceptionFrozen_ListPriceSap()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzReceptionFrozen_ListPriceSap();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Obtener el precio especifico mediante la lista de precios seleccionada
        public FrzReceptionFreshPriceCESAP FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzReceptionFresh_GetPrice(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        public FrzReceptionFrozenUploadSap FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSap obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RfsID != 0)
                    {
                        if (obj.itemsCaliber != null)
                        {
                            ManageItemsCaliber(uow, obj.itemsCaliber);
                        }
                        uow.FrozenProductionRepository.Attach<FrzReceptionFrozenUploadSap>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzReceptionFrozenUploadSap>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        private void ManageItemsCaliber(IFrozenProductionUoW uow, IEnumerable<FrzReceptionFrozenCaliberUploadSap> itemsCaliber)
        {
            foreach (var caliber in itemsCaliber)
            {
                var state = caliber.RfcID == 0 ? EFEntityState.Added : EFEntityState.Modified;
                uow.ChangeState(caliber, state);
            }
        }

        #endregion


        #region buscar recepcion guardada a subir a SAP por id
        public FrzReceptionFrozenUploadSapCE FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzReceptionFrozenSap_SearchByRcfID(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener los kg por Calibres
        public List<FrzReceptionFrozenCaliberUploadSapCE> FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzReceptionCaliberSap_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Editar los Kg por Caliber
        public List<FrzReceptionFrozenCaliberUploadSap> FrzReceptionCaliberSap_U(List<FrzReceptionFrozenCaliberUploadSap> obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.FrozenProductionRepository.Attach<FrzReceptionFrozenCaliberUploadSap>(obj);

                    //else
                    //{
                    //    uow.FrozenProductionRepository.Add<FrzReceptionFrozenCaliberUploadSap>(obj);
                    //}
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Unir lotes de transferencia
        public void FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzJoinLotTransferReception_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

        }
        #endregion


        #region verificar a subir a SAP  
        public FrzReceptionFrozenSapCE FrzverifLoadsap(FrzReceptionFrozenSapCE alb)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzverifLoadsap(alb);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}

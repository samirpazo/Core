using System;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Encrypt;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using SAP = SAPbobsCOM;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzSelectionLot_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzSelectionLot_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        #region Company - Datos de la empresa
        public PrfCompanyCE GetCompanySunshine()
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                return uow.FrozenProductionRepository.PrfCompany_GetCompany();
            }

        }
        #endregion



        public void FrzSelectionLot_SAP(FrzSelectionLotCE lot, SecUserSAPCE userSAP)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    int retval;
                    SAP.Recordset oRecordset;
                    SAP.Documents oEntradaOP;
                    SAPbobsCOM.Company oCompany;
                    decimal pesoEntradaOP;
                    decimal decrease;
                    string UpdatePriceList = string.Empty;
                    int ErrCode;
                    string ErrMsg = "";

                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));
                    //oCompany.StartTransaction();

                    //uow.BeginTransaction();
                    oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    DateTime dateDocument = new DateTime();
                    oRecordset.DoQuery("SELECT U_Flag FROM [DBO].[@SYP_VERIFICALP] WHERE '" + dateDocument.Year.ToString() + "-" + dateDocument.Month.ToString() + "-" + dateDocument.Day.ToString() + "' between U_FechaInicial and dateadd(d,1,U_FechaFinal) ");

                    UpdatePriceList = oRecordset.Fields.Item(0).Value;
                    if (UpdatePriceList == "0" || UpdatePriceList == string.Empty)
                    {
                        throw new Exception("Lista de precios no esta actualizada");
                    }

                    if (lot.TypeReception == 3)
                    {
                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                        oEntradaOP.Comments = "09-" + lot.Serie + "-" + lot.Number;
                        oEntradaOP.JournalMemo = "09-" + lot.Serie + "-" + lot.Number;
                    }
                    else
                    {
                        PrfCompanyCE objCpy = GetCompanySunshine();
                        //revisar si el número de ruc es de sunshine
                        if (lot.PrdDocumentNumber == objCpy.CpyDocument)
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                            oEntradaOP.Comments = "09-" + lot.Serie + "-" + lot.Number;
                            oEntradaOP.JournalMemo = "09-" + lot.Serie + "-" + lot.Number;
                        }
                        else
                        {
                            oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                            oEntradaOP.CardCode = lot.PrdCardCode;
                            oEntradaOP.CardName = lot.PrdCardName;
                            //oEntradaOP.DocCurrency = Me.cboMoneda.Text
                            // oEntradaOP.NumAtCard = "09-" + txtSerie.Text + "-" + txtNro.Text
                            oEntradaOP.NumAtCard = "09-" + lot.Serie + "-" + lot.Number;
                        }
                    }

                    oEntradaOP.DocDate = (DateTime)lot.RcfDateReception;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = "09";


                    if (lot.Serie.Length > 0 && lot.RcfWeightGuide > 0)
                    {
                        pesoEntradaOP = (decimal)lot.RcfWeightGuide;
                    }

                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = lot.Serie;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = lot.Number;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = lot.LlpQuantityJaba;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = "I";

                    if (lot.TypeReception == 3)
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = "---";
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = "---";
                    }
                    else
                    {
                        oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = lot.FagID;
                        oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = lot.FagLocation;
                    }


                    oEntradaOP.Lines.BatchNumbers.BatchNumber = lot.NumberLot.ToString();



                    if (lot.TypeReception == 3)
                    {
                        oEntradaOP.Lines.TaxCode = lot.IgvCheck;
                    }

                    oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_NRO_JABAS").Value = lot.LlpQuantityJaba;
                    oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_DIF_PESO").Value = lot.RcfWeightGuide;
                    //oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = lot.RcfWeightGuide; //primera y segunda
                    oEntradaOP.Lines.WarehouseCode = "02";

                    if (lot.Decrease > 0)
                    {
                        decrease = lot.Decrease;
                        oEntradaOP.Lines.Add();
                        //oEntradaOP.Lines.ItemCode = lblMP.Text;
                        oEntradaOP.Lines.UnitPrice = 0.001;
                        oEntradaOP.Lines.Quantity = (double)Math.Round(lot.Decrease, 2);
                        oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "Descarte";
                        oEntradaOP.Lines.WarehouseCode = "06";
                        oEntradaOP.Lines.BatchNumbers.BatchNumber = lot.NumberLot.ToString();
                        oEntradaOP.Lines.BatchNumbers.Quantity = (double)Math.Round(lot.Decrease, 2);
                    }

                    retval = oEntradaOP.Add();

                    //oCompany.GetLastError(ErrCode, ErrMsg);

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

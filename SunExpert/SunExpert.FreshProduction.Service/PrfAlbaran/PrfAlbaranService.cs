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
using System.Configuration;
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
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];
        public async Task<bool> LoadSAPAlbaranPrf_API(SecUserSAPCE userSAP, PrfAlbaranLotCE alb)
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
                    List<PrfAlbaranCardCode> PrfAlbaranData = uow.FreshProductionRepository.PrfAlbaranExtracData(alb);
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
                    if (alb.AlbID == 0)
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
                        oEntradaOP.U_SUN_REQID = alb.AlbID;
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
                                listCaliber = uow5.FreshProductionRepository.PrfAlbaranCaliber_S(filterPaymentCagory);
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

                    //actualizar estado
                    var alba = new PrfAlbaran()
                    {
                        AlbID = alb.AlbID,
                        RcfID = alb.RcfID,
                    };
                    uow.FreshProductionRepository.PrfAlbaran_verifSap(alba);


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
        public bool LoadSAPAlbaran(SecUserSAPCE userSAP, PrfAlbaranLotCE alb)
        {
            bool save = false;

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfAlbaranCardCode> PrfAlbaranData = uow.FreshProductionRepository.PrfAlbaranExtracData(alb);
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

                        if (alb.AlbID == 0)
                        {
                            throw new Exception("Tiene que estar registrado en Albaran primero antes de subir a SAP ");
                        }

                        oEntradaOP.DocDate = (DateTime)item.RcfDateReception;

                        oEntradaOP.UserFields.Fields.Item("U_SUN_REQID").Value = alb.AlbID; //verificar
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
                            List<PrfAlbaranCaliberCE> listCaliber;
                            using (IFreshProductionUoW uow5 = GetUoWInstance())
                            {
                                listCaliber = uow5.FreshProductionRepository.PrfAlbaranCaliber_S(filterPaymentCagory);
                            }

                            foreach (var cal in listCaliber)
                            {
                                if (cal.ClbQuantityKg > 0 && cal.CtgID == item2.CtgID)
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

                                    totalKiloByCaliber += (double)cal.ClbQuantityKg;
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
                    //uow.Rollback();
                    SAPHelper.CloseConection();
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                finally
                {
                    if (save == true)
                    {
                        PrfAlbaran obj = new PrfAlbaran();
                        obj.AlbID = alb.AlbID;
                        obj.SAP = 2;

                        //this.PrfAlbaran_I(obj);
                        this.PrfAlbaran_verifSap(obj);
                    }

                }

            }
        }

        #region - Cargar precios para albaran - C
        public List<PrfPriceCE> PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaran_LoadPrice(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Siguiente codigo de la tabla usuario
        public int NextCodeTableUser()
        {
            int NextCodeLineCatalogue;
            SAPbobsCOM.Recordset orecordset;

            orecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
            orecordset.DoQuery("Select MAX(CAST(CODE AS NUMERIC)) from [dbo].[@SYP_INFKGOP] ");

            if (orecordset.Fields.Item(0).Value == 0)
            {
                NextCodeLineCatalogue = 1;
            }
            else
            {
                NextCodeLineCatalogue = (int)(orecordset.Fields.Item(0).Value + 1);
            }

            return NextCodeLineCatalogue;
        }
        #endregion

        //public bool LoadSAPAlbaranOldPre(SecUserSAPCE userSAP, PrfAlbaranCE alb)
        //{

        //    using (IFreshProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            SAP.Recordset oRecordset;
        //            string ListaPreciosActualizada = string.Empty;
        //            string itemCodeF;
        //            string itemName;

        //            SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

        //            //Obtenemos todos los lotes que tiene el lote de recepción (lote de producción)
        //            List<PrfLotReceptionFreshCE> ListPrfLotReceptionFresh = uow.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);

        //            oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);

        //            DateTime fechaActual = DateTime.Now;

        //            //Obtener el precio
        //            PrfPriceLoadFilter pricefilter = new PrfPriceLoadFilter();
        //            pricefilter.RcfID = alb.RcfID;
        //            PrfPriceCE price = this.PrfAlbaran_LoadPrice(pricefilter);
        //            //fin de obtener el precio

        //            int CountListPrfLotReceptionFresh = ListPrfLotReceptionFresh.Count;

        //            //Obtener los codigo para itemCodeF, itemCodeI, itemName
        //            itemCodeF = alb.TypeCultive.ToString() + alb.TypeCrop.ToString() + alb.VrtID.ToString();
        //            itemName = alb.TypeCultiveName + alb.TypeCropName + alb.VrtName;

        //            //obtener el ruc de sunshine
        //            PrfCompanyCE company = uow.FreshProductionRepository.PrfCompany_GetCompany();

        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex;
        //        }
        //    }


        //    return true;
        //}

        //public bool LoadSAPAlbaranOld(SecUserSAPCE userSAP, PrfAlbaranCE alb)
        //{

        //    using (IFreshProductionUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            var albaran = new
        //            {
        //                LprID = 1,
        //                txtTotalPeso = "200",
        //                TypeCultive = 1,
        //                TypeCrop = 1,
        //                VrtID = 1061,
        //                TypeCultiveName = "",
        //                TypeCropName = "",
        //                VrtName = "",
        //                AlbIgv = 1,
        //            };


        //            SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

        //            string serie = "";
        //            string correlative = "";
        //            string[] arr;
        //            //BECalibresLoteProduccion;
        //            int j = 0;
        //            int k = 1;
        //            Boolean newLine = false;
        //            string itemCodeF;
        //            string itemName;
        //            //SAPbobsCOM.UserTable;
        //            SAP.Recordset oRecordset;
        //            SAPbobsCOM.Documents oEntradaOP;
        //            SAPbobsCOM.UserTable oUserTableInformacionKilogramosEntradaOP;
        //            string ListaPreciosActualizada = string.Empty;
        //            decimal totalkilosxquality = 0;
        //            decimal totalKilosxprocess = 0;
        //            //PrecioSAPCE creo que es un customizado para el precio
        //            try
        //            {

        //                int m = 0;
        //                float PesoCalibrado;

        //                //NOTAAAAAAAAAAAAA
        //                //int LprID = 1;

        //                List<PrfLotReceptionFreshCE> ListPrfLotReceptionFresh = new List<PrfLotReceptionFreshCE>();
        //                ListPrfLotReceptionFresh = uow.FreshProductionRepository.PrfAlbaranSAP_LotReceptionFresh(alb.RcfID);

        //                oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
        //                DateTime fechaActual = DateTime.Now;

        //                oRecordset.DoQuery("SELECT U_Flag FROM [DBO].[@SYP_VERIFICALP] WHERE '" + fechaActual.Year.ToString() + "-" + fechaActual.Month.ToString() + "-" + fechaActual.Day.ToString() + "' between U_FechaInicial and dateadd(d,1,U_FechaFinal) ");

        //                ListaPreciosActualizada = oRecordset.Fields.Item(0).Value;
        //                if (ListaPreciosActualizada == "0" || ListaPreciosActualizada == "")
        //                {
        //                    throw new Exception("Lista de precios no actualizado");
        //                }

        //                int CountListPrfLotReceptionFresh = ListPrfLotReceptionFresh.Count;

        //                //Obtener los codigo para itemCodeF, itemCodeI, itemName
        //                itemCodeF = albaran.TypeCultive.ToString() + albaran.TypeCrop.ToString() + albaran.VrtID.ToString();
        //                itemName = albaran.TypeCultiveName + albaran.TypeCropName + albaran.VrtName;

        //                //obtener el ruc de sunshine
        //                PrfCompanyCE company = uow.FreshProductionRepository.PrfCompany_GetCompany();


        //                for (int i = 0; i < CountListPrfLotReceptionFresh; i++)
        //                {
        //                    PrfLotReceptionFreshCE rbpb = ListPrfLotReceptionFresh[i];

        //                    if (rbpb.PrdID == null)
        //                    {
        //                        throw new Exception("El fundo: " + rbpb.FagName + " no tiene un productor asignado o inexistente");
        //                    }

        //                    double per = (rbpb.AmountJabas / rbpb.TotalJabas);
        //                    double percentage = Math.Round(per, 6);
        //                    double CalibratedWeight = Convert.ToSingle((Convert.ToSingle(albaran.txtTotalPeso)*percentage)/ rbpb.TotalJabas); //((float.Parse(albaran.txtTotalPeso)*percentage)/ rbpb.TotalJabas);
        //                    //actualizar el peso calibrado blRecepcion.ActualizarPesoCalibrado(beLoteRecLoteProd(m).LOTERECEPCION, PesoCalibrado)

        //                    arr = rbpb.MarNumberReferralGuide.Split('-');

        //                    if(arr.Length > 0)
        //                    {
        //                        serie = arr[0];
        //                        correlative = arr[1];
        //                    }

        //                    if (serie.Length > 0)
        //                    {
        //                        throw new Exception("La serie no puede ser mayor a 3 digitos");
        //                    }

        //                    //Entrada Cabecera objeto SAP....


        //                    if (rbpb.PrsDocumentNumber == "") //company.NumberDocument
        //                    {
        //                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oInventoryGenEntry);
        //                    }
        //                    else
        //                    {
        //                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.oPurchaseDeliveryNotes);
        //                        oEntradaOP.CardCode = rbpb.PrdCardCode;
        //                        oEntradaOP.CardName = rbpb.PrdCardName;
        //                    }

        //                    oEntradaOP.DocDate = (DateTime)rbpb.RcsDateReception;
        //                    //oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = company.Guide;//corregir
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = serie;
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = correlative;
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = rbpb.AmountJabas;
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_PESORECEP").Value = rbpb.WbbNetoWeightJabas;
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = rbpb.TypeDestiny; //corregir
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = rbpb.FagID;
        //                    oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = rbpb.ZonDescription;
        //                    //oEntradaOP.NumAtCard = company.Guide + "-" + serie + "-" + correlative;
        //                    //oEntradaOP.JournalMemo = company.Guide + "-" + serie + "-" + correlative;
        //                    oEntradaOP.UserFields.Fields.Item("U_SUN_LOTERECEPCIONID").Value = rbpb.MarNumberReferralGuide;
        //                    oUserTableInformacionKilogramosEntradaOP = SAPHelper.Company.UserTables.Item("SYP_INFKGOP");

        //                    //obtener toda la lista de variedades segun el cultivo
        //                    List<TasPaymentCategoryCE> numberQuality = uow.FreshProductionRepository.PrfAlbaran_GetSizeByCrop(rbpb.TypeCultive);

        //                    while (k <= numberQuality.Count)
        //                    {

        //                        PrfAlbaranFilter fil = new PrfAlbaranFilter();
        //                        fil.RcfID = rbpb.LprID;
        //                        fil.CtgID = (int)numberQuality[k].CtgID;
        //                        List<PrfAlbaranCaliberCE> ListQuality =  uow.FreshProductionRepository.PrfAlbaranCaliber_ByLotProduction(fil);

        //                        int numberListQuality = ListQuality.Count;

        //                        for (j = 0; j < numberListQuality; j++)
        //                        {
        //                            decimal amountKilos;

        //                            amountKilos = (decimal)ListQuality[j].ClbQuantityKg * Convert.ToDecimal( percentage);

        //                            totalkilosxquality += amountKilos;
        //                        }
        //                        if (totalkilosxquality > 0)
        //                        {
        //                            if (newLine)
        //                            {
        //                                uow.BeginTransaction();
        //                                oEntradaOP.Lines.Add();
        //                                uow.Commit();
        //                            }

        //                            oEntradaOP.Lines.ItemCode = rbpb.TypeDestiny+itemCodeF;
        //                            oEntradaOP.Lines.ItemDescription = rbpb.TypeDestiny+itemName;

        //                            //cargar precios
        //                            PrfPriceLoadFilter filter = new PrfPriceLoadFilter();
        //                            filter.FagID = rbpb.FagID;
        //                            filter.PrdID = rbpb.PrdID;
        //                            filter.MarID = rbpb.MarID;
        //                            filter.ZonID = rbpb.ZonID;
        //                            //filter.CtgID = ListQuality[j].CtgID;
        //                            PrfPriceCE price = this.LoadPricesSAP(filter);

        //                            if (price.Currency == "")
        //                            {
        //                                throw new Exception("No se ha cargado Precio");
        //                            }

        //                            oEntradaOP.Lines.UnitPrice = (double)price.PriceInitial;
        //                            oEntradaOP.Lines.Currency = price.Currency;

        //                            oEntradaOP.Lines.Quantity = Math.Round((double)totalkilosxquality, 2);
        //                            oEntradaOP.Lines.UserFields.Fields.Item("U_SYP_CALIDAD").Value = ListQuality[j].CtgDescription;

        //                            if (rbpb.PrsDocumentNumber == "") //company.NumberDocument
        //                            {
        //                                if (albaran.AlbIgv == 1)
        //                                {
        //                                    oEntradaOP.Lines.TaxCode = "IGV"; //corregir
        //                                }
        //                                else
        //                                {
        //                                    oEntradaOP.Lines.TaxCode = "EXE_IGV"; //corregir
        //                                }
        //                            }

        //                            oEntradaOP.Lines.WarehouseCode = "08"; //corregir
        //                            newLine = true;

        //                            itemCodeF = rbpb.TypeDestiny + itemCodeF;
        //                            itemName = rbpb.TypeDestiny + itemName;

        //                        }

        //                        totalkilosxquality = 0;
        //                        k = k + 1;

        //                    }

        //                    k = 1;
        //                    totalkilosxquality = 0;


        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //                LogHelper.Log(LogTarget.File, ex);
        //                throw ex;
        //            }


        //            SAPHelper.CloseConection();

        //            return true;
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex;
        //        }
        //    }



        //}


        public PrfPriceCE LoadPricesSAP(PrfPriceLoadFilter filter)
        {
            PrfPriceCE price = new PrfPriceCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    price = uow.FreshProductionRepository.PrfAlbaran_LoadPriceInitial(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return price;
        }



        #region Albaran - Save SAP

        #region  - Valida Guia de Cosecha, Formato
        public SerieCorrelativeSAPCE isValidatedGuide(PrfAlbaranSAP obj)
        {
            SerieCorrelativeSAPCE objSerCo = new SerieCorrelativeSAPCE();
            string serie = "";
            string correlative = "";
            string[] arr = new string[1];

            arr = obj.RcfNumberHarvestGuide.Split('-');

            if (arr.Length > 0) { serie = arr[0].Trim(); correlative = arr[1].Trim(); }

            if (serie.Trim().Length == 0) { serie = "000"; }

            if (correlative.Trim().Length == 0) { correlative = "0000"; }

            if (serie.Length > 3) { throw new Exception("La serie no puede ser mayor a 3 digitos."); }

            objSerCo.serie = serie;
            objSerCo.correlative = correlative;

            return objSerCo;
        }
        #endregion

        #region Company - Datos de la empresa
        public PrfCompanyCE GetCompanySunshine()
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                return uow.FreshProductionRepository.PrfCompany_GetCompany();
            }

        }
        #endregion

        #region sAP - NextUserCode
        public int NextUserCode()
        {
            int nextUserCode = 0;
            SAP.Recordset oRecordset;

            oRecordset = SAPHelper.Company.GetBusinessObject(SAP.BoObjectTypes.BoRecordset);
            oRecordset.DoQuery("Select MAX(CAST(CODE AS NUMERIC)) from [dbo].[@SYP_INFKGOP]");

            if (oRecordset.Fields.Item(0).Value == 0)
            {
                nextUserCode = 1;
            }
            else
            {
                nextUserCode = oRecordset.Fields.Item(0).Value + 1;
            }

            return nextUserCode;
        }
        #endregion

        public bool PrfAlbaranSAP_Save(PrfAlbaranSAP obj, SecUserSAPCE userSAP)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    string itemCodeF;
                    string itemCodeI;
                    string itemName;
                    string UpdatePriceList = string.Empty;

                    SAP.UserTable oUserTableInformationKGEntryOP;
                    SAP.Recordset oRecordset;
                    SAP.Documents oEntradaOP;
                    SAPHelper.OpenConection(userSAP.UssUserCode, Encrypter.Decrypt(userSAP.UssPassword));

                    uow.BeginTransaction();
                    oRecordset = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    DateTime dateDocument = new DateTime();
                    oRecordset.DoQuery("SELECT U_Flag FROM [DBO].[@SYP_VERIFICALP] WHERE '" + dateDocument.Year.ToString() + "-" + dateDocument.Month.ToString() + "-" + dateDocument.Day.ToString() + "' between U_FechaInicial and dateadd(d,1,U_FechaFinal) ");

                    UpdatePriceList = oRecordset.Fields.Item(0).Value;
                    if (UpdatePriceList == "0" || UpdatePriceList == string.Empty)
                    {
                        throw new Exception("Lista de precios no esta actualizada");
                    }


                    itemCodeF = "F" + "01101";//obj.TypeCultive + obj.TypeCrop + obj.VrtID;
                    itemCodeI = "I" + "01101";//obj.TypeCultive + obj.TypeCrop + obj.VrtID;
                    itemName = obj.TypeCultiveName + " " + obj.TypeCropName + " " + obj.VrtName;


                    SerieCorrelativeSAPCE objSerco = isValidatedGuide(obj);
                    PrfCompanyCE objCpy = GetCompanySunshine();


                    if (obj.PrdCardDocument == objCpy.CpyDocument)
                    {
                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                    }
                    else
                    {
                        oEntradaOP = SAPHelper.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseDeliveryNotes);
                        oEntradaOP.CardCode = obj.PrdCardCode;
                        oEntradaOP.CardName = obj.PrdCardName;
                    }


                    oEntradaOP.DocDate = obj.PrfDateReception;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDTO").Value = objCpy.CpyNumberGuide; //Numero de Guia
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDSO").Value = objSerco.serie;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_MDCO").Value = objSerco.correlative;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_NROJABAS").Value = obj.RcfQuantityJabas;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_PESORECEP").Value = obj.WbbNetWight;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_PROCEDENCIA").Value = "F";
                    oEntradaOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = obj.FltCode;
                    oEntradaOP.UserFields.Fields.Item("U_SYP_LOCALIDAD").Value = obj.ZonName;
                    oEntradaOP.NumAtCard = objCpy.CpyNumberGuide + "-" + objSerco.serie + "-" + objSerco.correlative;
                    oEntradaOP.JournalMemo = objCpy.CpyNumberGuide + "-" + objSerco.serie + "-" + objSerco.correlative;
                    oEntradaOP.UserFields.Fields.Item("U_SUN_LOTERECEPCIONID").Value = obj.RcfID;
                    oUserTableInformationKGEntryOP = SAPHelper.Company.UserTables.Item("SYP_INFKGOP");


                    if (obj.RcfQuantityKG > 0)
                    {
                        oUserTableInformationKGEntryOP.Code = NextUserCode().ToString();
                        oUserTableInformationKGEntryOP.Name = NextUserCode().ToString();

                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_LOTEPRODUC").Value = obj.RcfID;
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_LOTERECEP").Value = obj.RcfID;
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_PRODUCTOR").Value = obj.PrdCardName;
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_MDTD").Value = "3";
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_MDSD").Value = objSerco.serie;
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_MDCD").Value = objSerco.correlative;
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_CALIDAD").Value = "";  //beCalidad.Nombre
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_CALIBRE").Value = ""; //blCalibre.getCalibre(beCalibLoteProd.CalibreID).Nombre
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_KILOS").Value = 0; // Math.Round(Convert.ToDouble(beCalibLoteProd.CantKilos), 2) 'Convert.ToDouble((beCalibLoteProd.CantKilos * totalPesoxLR) / totalCalibrado)
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_FECHA").Value = obj.PrfDateReception; //beLoteRecLoteProd(m).FECHARECEPCION
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_FUNDO").Value = obj.FltCode; //beLoteRecLoteProd(m).FUNDOID
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_JABAS").Value = obj.RcfQuantityJabas; //beLoteRecLoteProd(m).CantJabas
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_CULTIVO").Value = obj.TypeCultiveName; // beLote.CultivoNombre
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_TIPOCULT").Value = obj.TypeCropName; //beLote.TipoCultivoNombre
                        oUserTableInformationKGEntryOP.UserFields.Fields.Item("U_SYP_VARIEDAD").Value = obj.VrtName; //beLote.VariedadNombre

                        oUserTableInformationKGEntryOP.Add();
                    }


                    //TODO: Revisar codigo inacesible


                    return true;

                    SAPHelper.CloseConection();
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    SAPHelper.CloseConection();
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Albaran - Paginated 

        public DataTableAdapter PrfAlbaran_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfAlbaran_P(dr);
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

        #region Albaran - Reporte 

        public DataTable PrfAlbaran_R(DataTableRequest dr)
        {

            DataTable list = new DataTable();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfAlbaran_R(dr);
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

        #region Albaran - Save
        public PrfAlbaran PrfAlbaran_I(PrfAlbaran obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AlbID != 0)
                    {
                        //PrfAlbaranFilter objFilter = new PrfAlbaranFilter();
                        //objFilter.RcfID = obj.RcfID;

                        //var resul = PrfAlbaran_S(objFilter);

                        //if (resul.AlbStatusSap == 2){throw new Exception("No se Puede Modificar ya fue subido a SAP");}
                        //else{
                        uow.FreshProductionRepository.Attach<PrfAlbaran>(obj);
                        //}

                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfAlbaran>(obj);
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

        #endregion

        #region Albaran - Anulate
        public PrfAlbaran PrfAlbaranAnulate_U(PrfAlbaran obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AlbID != 0 && obj.RcfID != 0)
                    {
                        uow.FreshProductionRepository.PrfAlbaranAnulate_U(obj);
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

        #endregion

        #region Albaran - Search Albaran
        public PrfAlbaranCE PrfAlbaran_S(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaran_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Albaran - Search Quality
        public List<PrfAlbaranQualityCE> PrfAlbaranQuality_S(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaranQuality_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Albaran - Search Caliber
        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaranCaliber_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public PrfAlbaranCE PrfAlbaran_verifSap(PrfAlbaran obj)
        {
            PrfAlbaranCE alb = new PrfAlbaranCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    alb = uow.FreshProductionRepository.PrfAlbaran_verifSap(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return alb;
        }

        #region AlbaranSap - Search Caliber
        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S_SAP(PrfAlbaranFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfAlbaranCaliber_S_SAP(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public List<PrfReceptionFreshData> getDataPrfReceptionFresh_L(int RcfID)
        {
            List<PrfReceptionFreshData> dta = new List<PrfReceptionFreshData>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FreshProductionRepository.getDataPrfReceptionFresh_L(RcfID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public List<PrfTasProducerData> getDataTasProducer_L(string PrsDocumentNumber)
        {
            List<PrfTasProducerData> dta = new List<PrfTasProducerData>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FreshProductionRepository.getDataTasProducer_L(PrsDocumentNumber);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public PrfReceptionFreshDataUpdate updatePrfReceptionFresh_U(PrfReceptionFreshDataUpdate objAlbaran)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.Attach<PrfReceptionFreshDataUpdate>(objAlbaran);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return objAlbaran;
            }
        }

    }

    public class PrecioSAPCE
    {
        public string PrcCurrency { get; set; }
        public decimal PrcPrice { get; set; }
    }


    public class SerieCorrelativeSAPCE
    {
        public string serie { get; set; }
        public string correlative { get; set; }
    }


}



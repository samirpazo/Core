using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAPbobsCOM;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.SAP;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {

        private static readonly string SAP_COMPANY = ConfigurationManager.AppSettings["SAP_COMPANY"];
        private static readonly string SAP_SERVER = ConfigurationManager.AppSettings["SAP_SERVER"];

        #region HmnJournalEntry
        public DataTableAdapter HmnJournalEntryCEByPagination(DataTableRequest dtr, HmnJournalEntryCE obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnJournalEntryCEByPagination(dtr, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public void HmnJournalEntryLoadSAP(SecUserSAPCE usr)
        {

            if (SAPHelper.OpenConection(usr.UssUserCode, Encrypter.Decrypt(usr.UssPassword)) == 0)
            {
                List<HmnJournalEntryCE> list = HmnJournalEntryCEListLoad();
                if (list.Count > 0)
                {
                    int serie;
                    #region GetSerie
                    Recordset recordSet = (Recordset)SAPHelper.Company.GetBusinessObject(BoObjectTypes.BoRecordset);
                    DateTime journaldate = list.First().ReferenceDate;
                    string qSerie = string.Format("select Series from [NNM1] where SeriesName='ASI{0}'", journaldate.ToString("yyMM"));
                    recordSet.DoQuery(qSerie);
                    serie = (int)recordSet.Fields.Item(0).Value;

                    if (serie <= 0)
                        throw new Exception("No se ha encontrado Serie SAP - ASI" + journaldate.ToString("yyMM"));

                    #endregion

                    #region Cargar a SAP

                    try
                    {
                        //  SAPHelper.Company.StartTransaction();
                        list.All(jdt =>
                        {
                            jdt.Series = serie;
                            jdt.TransID = CreateJournalEntrySAP(jdt);
                            jdt.JdtStatus = 1;
                            return true;
                        });

                        //if (SAPHelper.Company.InTransaction)
                        //  SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_Commit);

                        SAPHelper.CloseConection();

                        #endregion

                        #region Update TransID
                        using (IHumanResourceUoW uow = GetUoWInstance())
                        {
                            list.All(jdt =>
                            {
                                uow.HumanResourceRepository.HmnJournalEntryCEUpdate(jdt);
                                return true;
                            });
                        }
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        //if (SAPHelper.Company.InTransaction)
                        //    SAPHelper.Company.EndTransaction(BoWfTransOpt.wf_RollBack);
                        throw ex;
                    }
                }
            }
            else
                throw new Exception(SAPHelper.ErrorMessage);
        }

        public async Task HmnJournalEntryLoadSAP_API(SecUserSAPCE usr)
        {
            string sessionID = SAPSessionHelper.GetValidSession(
                usr.UssUserCode,
                Encrypter.Decrypt(usr.UssPassword),
                SAP_SERVER,
                SAP_COMPANY
            );

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                if (usr != null)
                {
                    List<HmnJournalEntryCE> list = HmnJournalEntryCEListLoad();
                    if (list.Count > 0)
                    {
                        int serie;
                        #region GetSerie
                        DateTime journaldate = list.First().ReferenceDate;
                        string date = journaldate.ToString("yyMM");
                        try
                        {
                            serie = uow.HumanResourceRepository.HmnJournalGetSerie(date);
                            if (serie <= 0)
                                throw new Exception("No se ha encontrado Serie SAP - ASI" + date);
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }

                        #endregion

                        #region Cargar a SAP

                        try
                        {
                            foreach (var jdt in list)
                            {
                                jdt.Series = serie;
                                jdt.sessionID = sessionID;
                                jdt.TransID = await CreateJournalEntrySAPAPI(jdt);
                                jdt.JdtStatus = 1;
                            }

                            #endregion

                            #region Update TransID

                            list.All(jdt =>
                            {
                                uow.HumanResourceRepository.HmnJournalEntryCEUpdate(jdt);
                                return true;
                            });

                            #endregion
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
                else
                    throw new Exception(SAPHelper.ErrorMessage);
            }
        }
        public List<HmnJournalEntryCE> HmnJournalEntryCEListLoad()
        {
            List<HmnJournalEntryCE> list;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnJournalEntryCEListLoad();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        private async Task<int> CreateJournalEntrySAPAPI(HmnJournalEntryCE obj)
        {
            dynamic journalEntry = new System.Dynamic.ExpandoObject();

            // Encabezado del asiento contable
            journalEntry.ReferenceDate = obj.ReferenceDate.ToString("yyyy-MM-dd");
            journalEntry.TaxDate = obj.ReferenceDate.ToString("yyyy-MM-dd");
            journalEntry.Memo = obj.Memo;
            journalEntry.Series = obj.Series;

            // Líneas del asiento contable
            var journalLines = new List<dynamic>();

            foreach (var line in obj.HmnJournalEntriesDetail.OrderBy(x => x.LineID))
            {
                dynamic journalLine = new System.Dynamic.ExpandoObject();

                line.ShortName = line.ShortName?.Trim() ?? "";

                if (!string.IsNullOrEmpty(line.ShortName))
                {
                    journalLine.ShortName = line.ShortName;
                }

                journalLine.AccountCode = line.AccountCode;
                journalLine.Debit = (double)line.Debit;
                journalLine.Credit = (double)line.Credit;
                journalLine.LineMemo = obj.Memo;
                journalLine.Reference1 = obj.Memo;
                journalLine.Reference2 = line.Ref2;
                journalLine.CostingCode = line.OcrCode1;
                journalLine.CostingCode2 = line.OcrCode2;
                journalLine.CostingCode3 = line.OcrCode3;

                // Agregar campos de usuario si es necesario
                journalLine.U_SYP_TIPOCTA = line.OcrCode3;

                journalLines.Add(journalLine);
            }

            journalEntry.JournalEntryLines = journalLines;

            // Convertir a JSON con formato
            string Url = $"{SAP_SERVER}/JournalEntries/JournalEntries?sessionID=" + obj.sessionID;

            using (var handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client_sap = new HttpClient(handler))
                {
                    client_sap.DefaultRequestHeaders.Add("Accept", "application/json");
                    var jsonContent = JsonConvert.SerializeObject(journalEntry, Formatting.Indented);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client_sap.PostAsync(Url, content);
                    string responseData = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        // Deserializar el string JSON escapado
                        string unescapedJson = JsonConvert.DeserializeObject<string>(responseData);
                        // Convertir a objeto JSON
                        JObject jsonObj = JObject.Parse(unescapedJson);
                        // Extraer el valor JdtNum
                        int jdtNum = jsonObj["JdtNum"].Value<int>();
                        return jdtNum;
                    }
                    else
                    {
                        //var errorObj = JsonConvert.DeserializeObject<dynamic>(responseData);
                        throw new Exception(responseData);
                    }
                }
            }

        }
        private int CreateJournalEntrySAP(HmnJournalEntryCE obj)
        {
            int errorCode;
            string errorMessage;

            JournalEntries jdt = (JournalEntries)SAPHelper.Company.GetBusinessObject(BoObjectTypes.oJournalEntries);

            jdt.Series = obj.Series;
            jdt.ReferenceDate = obj.ReferenceDate;
            jdt.Memo = obj.Memo;
            jdt.TaxDate = obj.ReferenceDate;

            obj.HmnJournalEntriesDetail.OrderBy(x => x.LineID).All(x =>
              {
                  x.ShortName = x.ShortName.Trim();

                  if (x.ShortName.Length > 0)
                      jdt.Lines.ShortName = x.ShortName;

                  jdt.Lines.AccountCode = x.AccountCode;
                  jdt.Lines.Debit = (double)x.Debit;
                  jdt.Lines.Credit = (double)x.Credit;
                  jdt.Lines.LineMemo = obj.Memo;
                  jdt.Lines.Reference1 = obj.Memo;
                  jdt.Lines.Reference2 = x.Ref2;
                  jdt.Lines.CostingCode = x.OcrCode1;
                  jdt.Lines.CostingCode2 = x.OcrCode2;
                  jdt.Lines.CostingCode3 = x.OcrCode3;

                  jdt.Lines.UserFields.Fields.Item("U_SYP_TIPOCTA").Value = x.OcrCode3;
                  jdt.Lines.Add();
                  return true;
              });

            var returnCode = jdt.Add();

            if (returnCode != 0)
            {
                SAPHelper.Company.GetLastError(out errorCode, out errorMessage);
                throw new Exception("(" + errorCode.ToString() + ") " + errorMessage);
            }
            else
            {
                obj.TransID = int.Parse(SAPHelper.Company.GetNewObjectKey());
            }
            return obj.TransID ?? 0;
        }
        public void HmnJournalEntryCEUpdate(HmnJournalEntryCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.HmnJournalEntryCEUpdate(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        #endregion
    }
}

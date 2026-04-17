using System;
using System.IO;
using System.Net;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasProducer_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasProducer_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public TasProducer TasProducer_Save(TasProducer obj)
        {
            TasProducer agf = new TasProducer();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.PrdID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasProducer>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasProducer>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public TasProducerCE TasProducerS(string dni)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasProducerS(dni);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }


        public void ProducerLoadSAP(TasProducer tasprd, SecUserSAPCE usr)
        {
            //if (SAPHelper.OpenConection(usr.UssUserCode, Encrypter.Decrypt(usr.UssPassword)) == 0)
            //{
            try
            {
                CreateProducerSAP(tasprd);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            //}
            //else
            //{
            //    throw new Exception(SAPHelper.ErrorMessage);
            //}
        }

        //public string CreateProducerSAP(TasProducer obj)
        //{
        //    int errorCode;
        //    string errorMessage;

        //    BusinessPartners prd = (BusinessPartners)SAPHelper.Company.GetBusinessObject(BoObjectTypes.oBusinessPartners);

        //    prd.CardName = obj.PrdCardCode;
        //    prd.GroupCode = 106;

        //    var returnCardCode = prd.Add();

        //    if (returnCardCode != 0)
        //    {
        //        SAPHelper.Company.GetLastError(out errorCode, out errorMessage);
        //        throw new Exception("(" + errorCode.ToString() + ")" + errorMessage);
        //    }
        //    else
        //    {
        //        obj.PrdCardCode = SAPHelper.Company.GetNewObjectKey();
        //    }

        //    return obj.PrdCardCode;
        //}


        public void CreateProducerSAP(TasProducer taspdr)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.TechnicalAssistanceRepository.CreateProducerSAP(taspdr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public string ConsultApi(string document, int TypeSupplier)
        {
            try
            {
                string Uri = "";
                if (document.Length == 8)
                {
                    Uri = "https://api.apis.net.pe/v1/dni?numero=" + document;
                }
                else if (document.Length == 11)
                {
                    Uri = "https://api.apis.net.pe/v1/ruc?numero=" + document;
                }
                else
                {
                    throw new Exception("El numero de documento ingresado no tiene un formato valido");
                }
                HttpWebRequest request = WebRequest.Create(Uri) as HttpWebRequest;
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded"; //"application/json; charset=utf-8";

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());

                string json = reader.ReadToEnd();


                var tamanio = json.Length;

                dynamic jsonObj;
                jsonObj = json.Insert(0, "[");
                jsonObj = jsonObj.Insert(tamanio + 1, "]");

                return jsonObj;


            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Error: {0}", ex.Message));
            }
        }


        public TasProducerBankCE TasProducerBank_S(int PrdID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasProducerBank_S(PrdID);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public TasProducerBank TasProducerBank_Save(TasProducerBank obj)
        {

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.BnkID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasProducerBank>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasProducerBank>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

            }
        }


    }
}

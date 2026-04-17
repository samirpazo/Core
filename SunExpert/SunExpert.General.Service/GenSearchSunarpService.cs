using System;
using System.IO;
using System.Net;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public string ConsultApi(string document)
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
    }
}

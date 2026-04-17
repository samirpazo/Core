using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        private readonly string _baseUrl = "https://webapp.apeseg.org.pe/consulta-soat/api";
        private readonly string _email = "notificaciones@apeseg.org.pe";
        private readonly string _password = "G3sepa13579!";

        private string _token;

        #region MngVehicle
        public MngVehicleCE MngVehicleCERecord(MngVehicleCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.ManagementRepository.MngVehicleCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public DataTableAdapter MngVehicleCEPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngVehicleCEPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public MngVehicle MngVehicleInsert(MngVehicle ins, int usrCreate)
        {
            ins.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngVehicle>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ins;
        }

        public MngVehicle MngVehicleUpdate(MngVehicle ins, int usrUpdate)
        {
            ins.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngVehicle>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ins;
        }

        public List<MngVehicleCE> MngVehicleCEList(MngVehicleCE veh)
        {
            List<MngVehicleCE> list;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngVehicleCEList(veh);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public DataTable MngVehicle_R(MngVehicleCE obj)
        {


            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngVehicle_R(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public MngVehicleCE MngVehicleCE_searchVehPlate(MngVehicleCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.ManagementRepository.MngVehicleCE_searchVehPlate(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        #endregion


        #region Consulta SOAT API
        public List<MngVehicleSoatResponseCE> MngVehicleVerifySoatApi(string plate)
        {
            try
            {
                _token = MngVehicleTokenSoatApi();

                var url = $"{_baseUrl}/certificados/placa/{plate}";
                var request = WebRequest.Create(url) as HttpWebRequest;
                request.Method = "GET";
                request.Headers.Add("Authorization", $"Bearer {_token}");
                request.Headers.Add("X-Source", "soat");
                request.Headers.Add("X-Referrer", "https://www.soat.com.pe/");
                request.Referer = "https://webapp.apeseg.org.pe/consulta-soat/resultados";

                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());

                var json = reader.ReadToEnd();

                var settings = new JsonSerializerSettings
                {
                    Culture = new System.Globalization.CultureInfo("es-PE"), // o "es-ES"
                    DateFormatString = "dd/MM/yyyy HH:mm",
                    DateParseHandling = DateParseHandling.DateTime
                };

                var list = JsonConvert.DeserializeObject<List<MngVehicleSoatResponseCE>>(json, settings);
                //var list = new List<MngVehicleSoatResponseCE>();

                //foreach (var item in rawList)
                //{
                //    var obj = new MngVehicleSoatResponseCE();

                //    obj.NombreCompania = item.NombreCompania;
                //    obj.FechaInicio = item["FechaInicio"];
                //    obj.FechaFin = item["FechaFin"];
                //    obj.Placa = item["Placa"];
                //    obj.NumeroPoliza = item["NumeroPoliza"];
                //    obj.NombreUsoVehiculo = item["NombreUsoVehiculo"];
                //    obj.NombreClaseVehiculo = item["NombreClaseVehiculo"];
                //    obj.Estado = item["Estado"];
                //    obj.CodigoUnicoPoliza = item["CodigoUnicoPoliza"];
                //    obj.CodigoSBSAseguradora = item["CodigoSBSAseguradora"];
                //    obj.FechaControlPolicial = item["FechaControlPolicial"];
                //    obj.NombreContratante = item["NombreContratante"];
                //    obj.NombreUbigeo = item["NombreUbigeo"];
                //    obj.NumeroSerieMotor = item["NumeroSerieMotor"];
                //    obj.NumeroSerieChasis = item["NumeroSerieChasis"];
                //    obj.NumeroAseguradora = item["NumeroAseguradora"];
                //    obj.TipoCertificado = item["TipoCertificado"];
                //    obj.FechaCreacion = TryParseDate(item["FechaCreacion"]);
                //    list.Add(obj);
                //}

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Error: {0}", ex.Message));
            }
        }
        #endregion

        #region Token Api SOAT
        public string MngVehicleTokenSoatApi()
        {
            try
            {
                var loginUrl = $"{_baseUrl}/login";
                var requestData = new
                {
                    email = _email,
                    password = _password
                };

                var body = JsonConvert.SerializeObject(requestData);
                var request = (HttpWebRequest)WebRequest.Create(loginUrl);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Referer = "https://webapp.apeseg.org.pe/consulta-soat/resultados";
                request.Accept = "*/*";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(body);
                    streamWriter.Flush();
                }
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());

                string json = reader.ReadToEnd();
                dynamic objJson = JsonConvert.DeserializeObject(json);
                _token = objJson?.access_token ?? "";

                return _token;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Error: {0}", ex.Message));
            }
        }
        #endregion

        DateTime? TryParseDate(object value)
        {
            if (value == null) return null;

            var str = value.ToString().Trim();
            if (string.IsNullOrWhiteSpace(str)) return null;

            if (DateTime.TryParseExact(str,
                new[] { "dd/MM/yyyy HH:mm", "dd/MM/yyyy" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var result))
            {
                return result;
            }

            return null;
        }
    }
}

using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Logistics.Service.DoceleGuide;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        #region Guardar
        public LgsReferralGuide LgsReferralGuide_Save(LgsReferralGuide obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.RegID != 0)
                    {
                        List<LgsReferralGuideDetail> details = obj.LgsReferralGuideDetails;
                        obj.LgsReferralGuideDetails = null;
                        List<LgsReferralGuideRelatedDocument> documents = obj.LgsReferralGuideRelatedDocuments;
                        obj.LgsReferralGuideRelatedDocuments = null;
                        List<LgsReferralGuideVehicle> vehicles = obj.LgsReferralGuideVehicles;
                        obj.LgsReferralGuideVehicles = null;
                        List<LgsReferralGuideDriver> drivers = obj.LgsReferralGuideDrivers;
                        obj.LgsReferralGuideDrivers = null;
                        uow.LogisticsRepository.Attach(obj);
                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].RegID = obj.RegID;
                                uow.LogisticsRepository.Attach(details[i]);
                            }
                        }

                        if (documents != null)
                        {
                            for (int i = 0; i < documents.Count; i++)
                            {
                                documents[i].RegID = obj.RegID;
                                uow.LogisticsRepository.Attach(documents[i]);
                            }
                        }

                        if (vehicles != null)
                        {
                            for (int i = 0; i < vehicles.Count; i++)
                            {
                                vehicles[i].RegID = obj.RegID;
                                uow.LogisticsRepository.Attach(vehicles[i]);
                            }
                        }

                        if (drivers != null)
                        {
                            for (int i = 0; i < drivers.Count; i++)
                            {
                                drivers[i].RegID = obj.RegID;
                                uow.LogisticsRepository.Attach(drivers[i]);
                            }
                        }
                    }
                    else
                    {
                        uow.LogisticsRepository.Add<LgsReferralGuide>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion

        #region Paginado
        public DataTableAdapter LgsReferralGuide_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsReferralGuide_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<LgsReferralGuideDetailCE> LgsReferralGuideDetail_L(LgsReferralGuideCE guide)
        {
            List<LgsReferralGuideDetailCE> list = new List<LgsReferralGuideDetailCE>();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsReferralGuideDetail_L(guide);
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

        #region Obtener documentos relacionados
        public List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocument_List(LgsReferralGuideCE guide)
        {
            List<LgsReferralGuideRelatedDocumentCE> list = new List<LgsReferralGuideRelatedDocumentCE>();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsReferralGuideRelatedDocument_List(guide);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public LgsReferralGuideCE LgsReferralGuideGenerateSerieNumber_U(LgsReferralGuideCE obj)
        {
            LgsReferralGuideCE guideBd = new LgsReferralGuideCE();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    guideBd = uow.LogisticsRepository.LgsReferralGuideGenerateSerieNumber_U(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return guideBd;
        }
        #endregion

        #region Obtener datos para el PDF
        public DataTable LgsReferralGuidePDF(LgsReferralGuideCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsReferralGuidePDF(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Actualizar con estado y respuesta de facele
        public LgsReferralGuide updateStateFacele(LgsReferralGuide guide, string path, int RegNumber)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    //primero buscamos en la carpeta de aceptados
                    string messagexml = "";
                    string nameFile = "R-20329725431-" + guide.RegSerie + "-" + RegNumber;
                    bool isOk = false;
                    string pathOk = path + "OK";
                    DirectoryInfo directok = new DirectoryInfo(pathOk);
                    foreach (var fi in directok.GetFiles(nameFile + "*"))
                    {
                        isOk = true;
                        string pathcomplete = pathOk + "\\" + fi.Name;
                        messagexml = this.readXml(pathcomplete);
                        if (messagexml != "")
                        {
                            break;
                        }
                    }
                    if (isOk)
                    {
                        guide.RegState = 2;
                        guide.RespFacele = messagexml;
                        guide.RegDatePortal = DateTime.Now;
                        uow.LogisticsRepository.Attach<LgsReferralGuide>(guide);
                        uow.SaveChangesTransaction();
                    }
                    //si no esta en ok buscamos en error
                    else
                    {
                        string pathError = path + "ERROR";
                        bool isError = false;
                        DirectoryInfo directerror = new DirectoryInfo(pathError);
                        //var filefound = directerror.GetFiles("*" + nameFile + "*").Last();
                        foreach (var er in directerror.GetFiles("*" + nameFile + "*").OrderByDescending(p => p.CreationTime))
                        {
                            isError = true;
                            string pathcomplete = pathError + "\\" + er.Name;
                            messagexml = this.readXml(pathcomplete);
                            if (messagexml != "")
                            {
                                break;
                            }
                        }
                        if (isError)
                        {
                            guide.RegState = 4;
                            guide.RespFacele = messagexml;
                            guide.RegDatePortal = DateTime.Now;
                            uow.LogisticsRepository.Attach<LgsReferralGuide>(guide);
                            uow.SaveChangesTransaction();
                        }
                    }

                    return guide;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return guide;
            }
        }
        #endregion

        #region Leer archivo xml
        public string readXml(string path)
        {
            string resp = "";
            StreamReader reader = new StreamReader(path, Encoding.UTF8, true);
            XmlSerializer serializer = new XmlSerializer(typeof(LgsReferralGuideXmlResponseCE));
            LgsReferralGuideXmlResponseCE result = (LgsReferralGuideXmlResponseCE)serializer.Deserialize(reader);

            if (result is null)
            {
                return "";
            }

            //XmlDocument doc = new XmlDocument();
            //doc.Load(path);
            //foreach (XmlNode node in doc.DocumentElement.ChildNodes)
            //{
            //    if (node.HasChildNodes)
            //    {
            //        if (node.ChildNodes[1] != null)
            //        {
            //            for (int i = 0; i < node.ChildNodes.Count; i++)
            //            {
            //                if (node.ChildNodes[i].Name == "descripcion")
            //                {
            //                    resp = node.ChildNodes[1].FirstChild.InnerText;
            //                }
            //            }

            //        }
            //    }
            //}

            //XmlSerializer serializer =
            //    new XmlSerializer(typeof(LgsReferralGuideXmlResponseCE));

            //// Declare an object variable of the type to be deserialized.
            //LgsReferralGuideXmlResponseCE obj;

            //using (Stream reader = new FileStream(path, FileMode.Open))
            //{
            //    // Call the Deserialize method to restore the object's state.
            //    obj = (LgsReferralGuideXmlResponseCE)serializer.Deserialize(reader);
            //}

            //if (obj is null)
            //{
            //    return "";
            //}

            return result.Response.Description;
            //return resp;
        }
        #endregion

        public LgsReferralGuideResponseFacele downloadGuideFacele(LgsReferralGuideFilter flt)
        {
            //GuideDocele.EmisionServiceClient emisionService = new EmisionServiceClient();
            DoceleGuide.EmisionServiceClient emisionService = new DoceleGuide.EmisionServiceClient();
            var formato = (formatoObtener)(flt.Format ?? 0);


            //var respApih = emisionService.Obtener("20329725431", "09", guide.RegSerie, guide.RegNumber, formatoObtener.HASH, 0);
            var respApi = emisionService.Obtener64("20329725431", "09", flt.RegSerie, flt.RegNumber, formato, 0);


            //Stream st = null;
            //return respApi.PDF;
            if (respApi.respuesta.estado == 2)
            {
                switch (formato)
                {
                    case formatoObtener.PDF:
                        return new LgsReferralGuideResponseFacele
                        {
                            Content = respApi.PDF,
                            ContentType = "application/pdf",
                            FileName = $"{flt.RegSerie}-{flt.RegNumber}.pdf"
                        };

                    case formatoObtener.XML:
                        return new LgsReferralGuideResponseFacele
                        {
                            Content = respApi.XML,
                            ContentType = "application/xml",
                            FileName = $"{flt.RegSerie}-{flt.RegNumber}.xml"
                        };

                    case formatoObtener.CDR:
                        var content = respApi.XML;
                        bool isXml = content != null && content.Length > 0 && content[0] == '<'; // Detectar si es XML o ZIP

                        return new LgsReferralGuideResponseFacele
                        {
                            Content = content,
                            ContentType = isXml ? "application/xml" : "application/zip",
                            FileName = isXml ? $"R-{flt.RegSerie}-{flt.RegNumber}.xml" : $"R-{flt.RegSerie}-{flt.RegNumber}.zip"
                        };

                    case formatoObtener.XML_SIGNED:
                        return new LgsReferralGuideResponseFacele
                        {
                            Content = respApi.XML_SIGNED,
                            ContentType = "application/xml",
                            FileName = $"SIGNED-{flt.RegSerie}-{flt.RegNumber}.xml"
                        };

                    default:
                        throw new Exception("Formato no soportado");
                }
            }
            else
            {
                throw new Exception(respApi.respuesta.descripcion);
            }
        }
        public byte[] getXmlGuideFacele(LgsReferralGuideCE guide)
        {
            //GuideDocele.EmisionServiceClient emisionService = new EmisionServiceClient();
            DoceleGuide.EmisionServiceClient emisionService = new DoceleGuide.EmisionServiceClient();

            //var respApih = emisionService.Obtener("20329725431", "09", guide.RegSerie, guide.RegNumber, formatoObtener.HASH, 0);
            var respApi = emisionService.Obtener64("20329725431", "09", guide.RegSerie, guide.RegNumber, formatoObtener.XML, 0);


            //Stream st = null;
            return respApi.XML;
        }

        public string getUrlSunatGuideFacele(LgsReferralGuideCE guide)
        {
            string urlSunat = "";
            DoceleGuide.EmisionServiceClient emisionService = new DoceleGuide.EmisionServiceClient();

            var respApi = emisionService.Obtener64("20329725431", "09", guide.RegSerie, guide.RegNumber, formatoObtener.CDR, 0);
            if (respApi == null)
            {
                return "";
            }
            var repso = respApi.XML;
            ApplicationResponse document = new ApplicationResponse();
            XmlDocument doc = new XmlDocument();
            using (MemoryStream ms = new MemoryStream(repso))
            {
                doc.Load(ms);
                var children = doc.ChildNodes;
                if (children.Count > 0)
                {
                    // Crea el XmlNamespaceManager para manejar los espacios de nombres
                    XmlNamespaceManager namespaceManager = new XmlNamespaceManager(doc.NameTable);
                    namespaceManager.AddNamespace("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
                    namespaceManager.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");

                    // Obtén el nodo DocumentReference
                    XmlNode documentReferenceNode = doc.SelectSingleNode("//cac:DocumentResponse/cac:DocumentReference", namespaceManager);

                    if (documentReferenceNode != null)
                    {
                        // Obtén el valor del ID y el DocumentDescription, si es necesario
                        string idValue = documentReferenceNode.SelectSingleNode("cbc:ID", namespaceManager)?.InnerText;
                        urlSunat = documentReferenceNode.SelectSingleNode("cbc:DocumentDescription", namespaceManager)?.InnerText;

                        return urlSunat;
                    }
                }
                return "";
            }
        }

        #region Consultar estado SUNAT
        public LgsReferralGuideResponseSunatCE getStatusGuideSunat(LgsReferralGuide guide, int RegNumber)
        {
            LgsReferralGuideResponseSunatCE resp = new LgsReferralGuideResponseSunatCE();

            DoceleGuide.EmisionServiceClient clientdocele = new DoceleGuide.EmisionServiceClient();

            var query = clientdocele.Consultar("20329725431", "09", guide.RegSerie, RegNumber.ToString(), guide.RegDate, null, 0);
            int codeResponse = query.respuesta.estado;

            if (codeResponse == 2)
            {
                var respsunat = query.registros.First();
                resp.estadoSunat = respsunat.estadoSUNAT;
                resp.descripcion = respsunat.descripcionSUNAT;
            }

            if (resp.estadoSunat == "2")
            {
                using (ILogisticsUoW uow = GetUoWInstance())
                {
                    guide.RegState = 5;
                    guide.RespFacele = resp.descripcion;
                    guide.RegDatePortal = DateTime.Now;
                    uow.LogisticsRepository.Attach<LgsReferralGuide>(guide);
                    uow.SaveChangesTransaction();
                }
            }
            if (resp.estadoSunat == "4")
            {
                using (ILogisticsUoW uow = GetUoWInstance())
                {
                    guide.RegState = 7;
                    guide.RespFacele = resp.descripcion;
                    guide.RegDatePortal = DateTime.Now;
                    uow.LogisticsRepository.Attach<LgsReferralGuide>(guide);
                    uow.SaveChangesTransaction();
                }
            }

            return resp;
        }
        #endregion

        #region Obtener lista para vehiculos
        public List<LgsReferralGuideVehicleCE> LgsReferralGuideVehicle_List(LgsReferralGuideCE obj)
        {
            List<LgsReferralGuideVehicleCE> list = new List<LgsReferralGuideVehicleCE>();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsReferralGuideVehicle_List(obj);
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

        #region Obtener todos los conductores
        public List<LgsReferralGuideDriverCE> LgsReferralGuideDriver_List(LgsReferralGuideCE obj)
        {
            List<LgsReferralGuideDriverCE> list = new List<LgsReferralGuideDriverCE>();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsReferralGuideDriver_List(obj);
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

        #region Estructura de guías para asistencia tecnica
        public ReferralGuideXml LgsStructureGuideAT(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details)
        {
            var xml = new ReferralGuideXml();

            xml.TypeGuide = "09";//31
            xml.Correlative = guide.RegNumber;
            xml.Serie = guide.RegSerie;
            xml.Obs = obj.RegObservation;

            xml.Conditions = new Conditions
            {
                BroadcastDate = obj.RegDate.ToString("yyyy-MM-dd"),
            };

            xml.Emisor = new Emisor
            {
                TypeIdentification = "6",
                IdentificationNumber = company.CpyRuc,
                Name = company.CpyBusinessName
            };

            //adquiriente - destination
            xml.Acquirer = new Acquirer
            {
                TypeIdentification = obj.TypeDocumentDestinationCode,
                IdentificationNumber = obj.RegDocumentNumberDestination,
                Name = obj.RegBusinessNameDestination
            };

            xml.DataSend = new DataSend
            {
                TransferIdentifier = obj.TypeTransferReasonIdentificador,
                TransferReason = obj.TypeTransferReasonCode,
                TransferReasonDescription = obj.TypeTransferReasonName,//as
                                                                       //TransferGrossWeight = obj.RegGrossWeightCargo.Value,//--
                /*TransferUnitMeasureGrossWeight = obj.RegUnitMeasurementCargoName,*///-
                                                                                     //UnitMeasureLoad = obj.RegUnitMeasurementCargoName,//--
                                                                                     //NumberBundlesPallets = "12",
                                                                                     //ContainerNumber = obj.RegNumberContainer1,
                                                                                     //PrecinctNumber = obj.RegSealContainer1,
                                                                                     /////ContainerNumber = "SEGU9396273",
                                                                                     ///////PrecinctNumber = "SUN0008126",
                                                                                     //ContainerNumber2 = "15",
                                                                                     //PrecinctNumber2 = "16",
                TransferModality = "0" + obj.TypeTransport.ToString(),//carlos"01"
                TransferDateStart = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"), //carlos
                TransferDateDeliveryCarrier = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"),
            };

            if (obj.TypeTransferReasonCode == "08" || obj.TypeTransferReasonCode == "09" || obj.TypeTransferReasonCode == "13"
                || obj.TypeTransferReasonCode == "03" || obj.TypeTransferReasonCode == "01" || obj.TypeTransferReasonCode == "04"
                || obj.TypeTransferReasonCode == "06")
            {
                xml.DataSend.UnitMeasureLoad = obj.RegUnitMeasurementCargoName;
                xml.DataSend.TransferGrossWeight = obj.RegGrossWeightCargo.Value.ToString();
                xml.DataSend.TransferUnitMeasureGrossWeight = obj.RegUnitMeasurementCargoName;
            }

            //punto  de partida
            xml.DeparturePointTransfer = new DeparturePointTransfer
            {
                Ubigeous = obj.UbigeousStartPoint,
                FullAddress = obj.RegAddressStartPoint
            };

            //punto de llegada
            xml.ArrivalPointTransfer = new ArrivalPointTransfer
            {
                Ubigeous = obj.UbigeousArrivalPoint,
                FullAddress = obj.RegAddressArrivalPoint,
            };

            if (obj.TypeTransferReasonCode == "04")
            {
                xml.ArrivalPointTransfer.RucNumber = company.CpyRuc;
                xml.ArrivalPointTransfer.Code = obj.RegStablishmentCodeArrival;
                xml.DeparturePointTransfer.RucNumber = company.CpyRuc;
                xml.DeparturePointTransfer.Code = obj.RegStablishmentCodeStart;
            }

            if (obj.TypeTransport == 2)
            {
                xml.MainVehicle = new XmlVehicle
                {
                    //IdentificationNumber = "QW",
                    PlateNumber = obj.RegPlateTransport
                };

                xml.MainDriver = new XmlDriver
                {
                    TypeIdentification = obj.RegTypeDocumentTransportCode.ToString(),//cambio verid
                    IdentificationNumber = obj.RegDocumentNumberTransport,
                    NameDriver = obj.RegNamesDriver,
                    LastNameDriver = obj.RegLastNameDriver,
                    LicenseNumber = obj.RegDriverLicenceTransport,
                    TypeDriver = "Principal"
                };
            }

            if (obj.TypeTransport == 1)
            {

                //empresa tranportista
                xml.Carrier = new Carrier
                {
                    TypeIdentification = "6",
                    IdentificationNumber = obj.RegRucTransport,
                    BusinessName = obj.RegBusinessNameTransport,
                };
            }

            var PlateNumberSecon = "";
            //vehiculos secundarios samir
            List<LgsReferralGuideVehicleCE> vehiclesecondary = this.LgsReferralGuideVehicle_List(obj);
            if (vehiclesecondary.Count > 0)
            {
                PlateNumberSecon = $" - {vehiclesecondary[0]?.RgvPlate}";
                xml.SecondaryVehicle = vehiclesecondary.Select(x => new XmlVehicle
                {
                    PlateNumber = x.RgvPlate
                }).ToList();
            }

            xml.DetailGoods = details.Select(x => new DetailGoods
            {
                ItemOrderNumber = Convert.ToInt32(x.RgdLine),//carlos
                Quantity = x.RgdQuantity.Value,
                UnitMeasure = x.RgdUnitMeasurementName,
                Descripcion = x.RgdDescription,
                //Code = "",
                //CodeSunat = "",
                //CodigoGtin = "",
                //TaxConcept = "",
                //CodeConcept = "",
                //Subheading = "",
                //Indicator = 0,
                //Numeration = "",
                //SerialNumber = "",
                //Lotnumber = "20",
                //Header = "",
                //Body = "",
            }).ToList();


            var additionals = new List<AdditionalObservation>();
            additionals.Add(new AdditionalObservation
            {
                Name = "VEHICULO_DESCRIPCION_MARCA",
                contenido = $"{obj.RegBrandTransport} {obj.RegPlateTransport}{PlateNumberSecon}"
            });
            additionals.Add(new AdditionalObservation
            {
                Name = "PESO_NETO",
                contenido = obj.RegNetWeightCargo.ToString()
            });


            xml.AdditionalObservation = additionals;

            return xml;
        }
        #endregion

        #region Estructura de guías para logistica
        public ReferralGuideXml LgsStructureGuideLogistic(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details)
        {
            var xml = new ReferralGuideXml();

            xml.TypeGuide = "09";//31
            xml.Correlative = guide.RegNumber;
            xml.Serie = guide.RegSerie;
            xml.Obs = obj.RegObservation;

            xml.Conditions = new Conditions
            {
                BroadcastDate = obj.RegDate.ToString("yyyy-MM-dd"),
            };

            xml.Emisor = new Emisor
            {
                TypeIdentification = "6",
                IdentificationNumber = company.CpyRuc,
                Name = company.CpyBusinessName
            };

            //adquiriente - destination
            xml.Acquirer = new Acquirer
            {
                TypeIdentification = obj.TypeDocumentDestinationCode,
                IdentificationNumber = obj.RegDocumentNumberDestination,
                Name = obj.RegBusinessNameDestination
            };

            xml.DataSend = new DataSend
            {
                TransferIdentifier = "SUNAT_Envio",
                TransferReason = obj.TypeTransferReasonCode,
                TransferReasonDescription = obj.TypeTransferReasonName,
                TransferModality = "0" + obj.TypeTransport.ToString(),//carlos"01"
                TransferDateStart = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"), //carlos
                TransferDateDeliveryCarrier = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"),
            };

            if (obj.TypeTransferReasonCode == "08" || obj.TypeTransferReasonCode == "09" || obj.TypeTransferReasonCode == "13" ||
                obj.TypeTransferReasonCode == "02" || obj.TypeTransferReasonCode == "04" || obj.TypeTransferReasonCode == "06" || obj.TypeTransferReasonCode == "01")
            {
                xml.DataSend.UnitMeasureLoad = obj.RegUnitMeasurementCargoName;
                xml.DataSend.TransferGrossWeight = obj.RegGrossWeightCargo.Value.ToString();
                xml.DataSend.TransferUnitMeasureGrossWeight = obj.RegUnitMeasurementCargoName;
            }


            //punto  de partida
            xml.DeparturePointTransfer = new DeparturePointTransfer
            {
                Ubigeous = obj.UbigeousStartPoint,
                FullAddress = obj.RegAddressStartPoint
            };

            //punto de llegada
            xml.ArrivalPointTransfer = new ArrivalPointTransfer
            {
                Ubigeous = obj.UbigeousArrivalPoint,
                FullAddress = obj.RegAddressArrivalPoint,
            };
            if (obj.TypeTransferReasonCode == "04")
            {
                xml.ArrivalPointTransfer.RucNumber = company.CpyRuc;
                xml.ArrivalPointTransfer.Code = obj.RegStablishmentCodeArrival;
                xml.DeparturePointTransfer.RucNumber = company.CpyRuc;
                xml.DeparturePointTransfer.Code = obj.RegStablishmentCodeStart;
            }

            if (obj.TypeTransport == 2)
            {
                xml.MainVehicle = new XmlVehicle
                {
                    //IdentificationNumber = "QW",
                    PlateNumber = obj.RegPlateTransport
                };
                xml.MainDriver = new XmlDriver
                {
                    TypeIdentification = obj.RegTypeDocumentTransportCode.ToString(),//cambio
                    IdentificationNumber = obj.RegDocumentNumberTransport,
                    NameDriver = obj.RegNamesDriver,
                    LastNameDriver = obj.RegLastNameDriver,
                    LicenseNumber = obj.RegDriverLicenceTransport,
                    TypeDriver = "Principal"
                };
            }

            if (obj.TypeTransport == 1)
            {

                //empresa tranportista
                xml.Carrier = new Carrier
                {
                    TypeIdentification = "6",
                    IdentificationNumber = obj.RegRucTransport,
                    BusinessName = obj.RegBusinessNameTransport,
                };
            }

            xml.DetailGoods = details.Select(x => new DetailGoods
            {
                ItemOrderNumber = Convert.ToInt32(x.RgdLine),//carlos
                Quantity = x.RgdQuantity.Value,
                UnitMeasure = x.RgdUnitMeasurementName,
                Descripcion = x.RgdDescription,
                //Code = "",
                //CodeSunat = "",
                //CodigoGtin = "",
                //TaxConcept = "",
                //CodeConcept = "",
                //Subheading = "",
                //Indicator = 0,
                //Numeration = "",
                //SerialNumber = "",
                //Lotnumber = "20",
                //Header = "",
                //Body = "",
            }).ToList();


            var additionals = new List<AdditionalObservation>();
            additionals.Add(new AdditionalObservation
            {
                Name = "VEHICULO_DESCRIPCION_MARCA",
                contenido = $"{obj.RegBrandTransport} {obj.RegPlateTransport}"
            });
            additionals.Add(new AdditionalObservation
            {
                Name = "PESO_NETO",
                contenido = obj.RegNetWeightCargo.ToString()
            });


            xml.AdditionalObservation = additionals;

            return xml;
        }
        #endregion

        #region Estructura de guías para Comercial
        public ReferralGuideXml LgsStructureGuideComex(LgsReferralGuideCE obj, LgsReferralGuideCE guide, GenCompanyCE company, List<LgsReferralGuideDetailCE> details, List<LgsReferralGuideRelatedDocumentCE> documentsrelation)
        {
            var xml = new ReferralGuideXml();

            xml.TypeGuide = "09";//31
            xml.Correlative = guide.RegNumber;
            xml.Serie = guide.RegSerie;
            xml.Obs = obj.RegObservation;

            //condicio
            xml.Conditions = new Conditions
            {
                BroadcastDate = obj.RegDate.ToString("yyyy-MM-dd"),
            };

            xml.Emisor = new Emisor
            {
                TypeIdentification = "6",
                IdentificationNumber = company.CpyRuc,
                Name = company.CpyBusinessName
            };

            //adquiriente - destination
            xml.Acquirer = new Acquirer
            {
                TypeIdentification = obj.TypeDocumentDestinationCode,
                IdentificationNumber = obj.RegDocumentNumberDestination,
                Name = obj.RegBusinessNameDestination
            };

            //datos de envio
            xml.DataSend = new DataSend
            {
                TransferIdentifier = "SUNAT_Envio",
                TransferReason = obj.TypeTransferReasonCode,
                TransferReasonDescription = obj.TypeTransferReasonName,
                ContainerNumber = obj.RegNumberContainer1,
                PrecinctNumber = obj.RegSealContainer1,
                ContainerNumber2 = obj.RegNumberContainer2,
                PrecinctNumber2 = obj.RegSealContainer2,
                TransferModality = "0" + obj.TypeTransport.ToString(),//carlos"01"
                TransferDateStart = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"), //carlos
                TransferDateDeliveryCarrier = obj.RegDateDeliveryTransport.ToString("yyyy-MM-dd"),
            };

            if (obj.TypeTransport == 1 && obj.TypeTransferReason != 11)
            {
                xml.DataSend.IndicatorRecord = "SUNAT_Envio_IndicadorVehiculoConductoresTransp";
            }

            if (obj.TypeTransferReasonCode == "08" || obj.TypeTransferReasonCode == "09" || obj.TypeTransferReasonCode == "13"
                || obj.TypeTransferReasonCode == "03" || obj.TypeTransferReasonCode == "06" || obj.TypeTransferReasonCode == "02" || obj.TypeTransferReasonCode == "01")
            {
                xml.DataSend.TransferGrossWeight = obj.RegGrossWeightCargo.Value.ToString();
                xml.DataSend.TransferUnitMeasureGrossWeight = obj.RegUnitMeasurementCargoName;
                xml.DataSend.UnitMeasureLoad = obj.RegUnitMeasurementCargoName;
            }

            if (obj.TypeTransferReasonCode == "08" || obj.TypeTransferReasonCode == "09")
            {
                xml.DataSend.GrossCargoWeight = obj.RegGrossWeightCargo.Value.ToString();
                xml.DataSend.IndicatorTransferTotal = "SUNAT_Envio_IndicadorTrasladoTotalDAMoDS";
            }


            //empresa tranportista
            if (obj.TypeTransport == 1)
            {
                xml.Carrier = new Carrier
                {
                    TypeIdentification = "6",
                    IdentificationNumber = obj.RegRucTransport,
                    BusinessName = obj.RegBusinessNameTransport,
                };
            }

            //vehiculo principal
            if (obj.RegPlateTransport != "")
            {
                xml.MainVehicle = new XmlVehicle
                {
                    PlateNumber = obj.RegPlateTransport
                };
            }

            var PlateNumberSecon = "";
            //vehiculos secundarios
            List<LgsReferralGuideVehicleCE> vehiclesecondary = this.LgsReferralGuideVehicle_List(obj);
            if (vehiclesecondary.Count > 0)
            {
                PlateNumberSecon = $" - {vehiclesecondary[0]?.RgvPlate}";
                xml.SecondaryVehicle = vehiclesecondary.Select(x => new XmlVehicle
                {
                    PlateNumber = x.RgvPlate
                }).ToList();
            }

            if (obj.RegDocumentNumberTransport == "2")
            {
                obj.RegDocumentNumberTransport = "4";
            }
            //conductor principal
            if (obj.RegTypeDocumentTransport == 2)//si es carnet de extranjeria
            {
                obj.RegTypeDocumentTransport = 4;
            }
            if (obj.RegDriverLicenceTransport != "")
            {
                xml.MainDriver = new XmlDriver
                {

                    TypeIdentification = obj.RegTypeDocumentTransportCode.ToString(),//samir
                    IdentificationNumber = obj.RegDocumentNumberTransport,
                    NameDriver = obj.RegNamesDriver,
                    LastNameDriver = obj.RegLastNameDriver,
                    LicenseNumber = obj.RegDriverLicenceTransport,
                    TypeDriver = "Principal"
                };
            }


            //conductor secundario
            List<LgsReferralGuideDriverCE> driversecondary = this.LgsReferralGuideDriver_List(obj);
            if (driversecondary.Count > 0)
            {
                xml.SecondaryDriver = driversecondary.Select(x => new XmlDriver
                {
                    TypeIdentification = x.TypeDocument.ToString(),
                    IdentificationNumber = x.RdrDocumentNumber,
                    NameDriver = x.RdrName,
                    LastNameDriver = x.RdrLastName,
                    LicenseNumber = x.RdrLicense,
                    TypeDriver = "Secundario"
                }).ToList();
            }

            //documentos relacionados exportación
            if (obj.TypeTransferReason == 12 || obj.TypeTransferReason == 11)
            {
                xml.RelationalDocument = documentsrelation.Select(x => new RelationalDocument
                {
                    DocumentType = x.TypeDocumentName,
                    Number = x.RdoNumberDocument,
                    NumberRuc = company.CpyRuc,
                    Type = x.TypeDocument.ToString()

                }).ToList();
            }

            if (obj.TypeTransferReason == 11)
            {
                xml.AirportEmbar = new AirportEmbar
                {
                    AirportCode = obj.RegCodeAirport,
                    Name = obj.RegNameAirport
                };
                xml.DataSend.NumberBundlesPallets = obj.RegNumberLumpsPallet.ToString();
            }

            //punto  de partida
            xml.DeparturePointTransfer = new DeparturePointTransfer
            {
                Ubigeous = obj.UbigeousStartPoint,
                FullAddress = obj.RegAddressStartPoint
            };

            //punto de llegada
            xml.ArrivalPointTransfer = new ArrivalPointTransfer
            {
                Ubigeous = obj.UbigeousArrivalPoint,
                FullAddress = obj.RegAddressArrivalPoint,
                RucNumber = obj.RegDocumentNumberDestination,
                //Code = obj.RegStablishmentCodeArrival
            };
            //referralGuide.TypeTransferReason == 12 || referralGuide.TypeTransferReason == 11 || referralGuide.TypeTransferReason == 6"
            if (obj.TypeTransferReason == 12 || obj.TypeTransferReason == 11 || obj.TypeTransferReason == 6)
            {
                xml.ArrivalPointTransfer.Code = obj.RegStablishmentCodeArrival;
            }

            xml.DetailGoods = details.Select(x => new DetailGoods
            {
                ItemOrderNumber = Convert.ToInt32(x.RgdLine),//carlos
                Quantity = x.RgdQuantity.Value,
                UnitMeasure = x.RgdUnitMeasurementName,
                Descripcion = x.RgdDescription,
            }).ToList();

            var additionals = new List<AdditionalObservation>();
            additionals.Add(new AdditionalObservation
            {
                Name = "VEHICULO_DESCRIPCION_MARCA",
                contenido = $"{obj.RegBrandTransport} {obj.RegPlateTransport}{PlateNumberSecon}"
            });
            additionals.Add(new AdditionalObservation
            {
                Name = "PESO_NETO",
                contenido = obj.RegNetWeightCargo.ToString()
            });


            xml.AdditionalObservation = additionals;

            return xml;
        }
        #endregion

    }
}

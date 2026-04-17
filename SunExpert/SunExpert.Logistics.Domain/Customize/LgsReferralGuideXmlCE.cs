using System.Collections.Generic;
using System.Xml.Serialization;

namespace SunExpert.Logistics.Domain.Customize
{
    //
    [XmlRoot(ElementName = "Comprobante", Namespace = "http://facele.pe/docele/schemas/v11/Comprobante")]

    public class LgsReferralGuideXmlCE
    {
        [XmlElement(ElementName = "guia")]
        public ReferralGuideXml ReferralGuideXml { get; set; }

        //[XmlAttribute(AttributeName = "xmlns" )]
        //public string ShemaFacele { get; set; }
    }

    public class ReferralGuideXml
    {
        [XmlElement(ElementName = "tipoGuia")]
        public string TypeGuide { get; set; }

        [XmlElement(ElementName = "serie")]
        public string Serie { get; set; }

        [XmlElement(ElementName = "correlativo")]
        public string Correlative { get; set; }

        [XmlElement(ElementName = "observaciones")]
        public string Obs { get; set; }

        [XmlElement(ElementName = "guiaRemisionReferencia")]
        public GuideRemisionReference GuideRemisionReference { get; set; }//

        [XmlElement(ElementName = "documentoRelacionado")]
        public List<RelationalDocument> RelationalDocument { get; set; }

        [XmlElement(ElementName = "condiciones")]
        public Conditions Conditions { get; set; }

        [XmlElement(ElementName = "emisor")]
        public Emisor Emisor { get; set; }

        [XmlElement(ElementName = "adquiriente")]
        public Acquirer Acquirer { get; set; }

        [XmlElement(ElementName = "proveedor")]
        public Supplier Supplier { get; set; }

        [XmlElement(ElementName = "comprador")]
        public Buyer Buyer { get; set; }

        [XmlElement(ElementName = "datosEnvio")]
        public DataSend DataSend { get; set; }

        [XmlElement(ElementName = "transportista")]
        public Carrier Carrier { get; set; }

        [XmlElement(ElementName = "vehiculoPrincipal")]
        public XmlVehicle MainVehicle { get; set; }

        [XmlElement(ElementName = "vehiculoSecundario")]
        public List<XmlVehicle> SecondaryVehicle { get; set; }

        [XmlElement(ElementName = "conductorPrincipal")]
        public XmlDriver MainDriver { get; set; }

        [XmlElement(ElementName = "conductorSecundario")]
        public List<XmlDriver> SecondaryDriver { get; set; }

        [XmlElement(ElementName = "trasladoPuntoLlegada")]
        public ArrivalPointTransfer ArrivalPointTransfer { get; set; }

        [XmlElement(ElementName = "trasladoPuntoPartida")]
        public DeparturePointTransfer DeparturePointTransfer { get; set; }

        [XmlElement(ElementName = "puertoAeropuertoEmbarqueDesembarque")]
        public AirportEmbar AirportEmbar { get; set; }

        //[XmlArrayItem("detalle")]
        //[XmlArray("detalleBienes")]
        [XmlElement(ElementName = "detalleBienes")]
        public List<DetailGoods> DetailGoods { get; set; }

        [XmlElement(ElementName = "observacionAdicional")]
        public List<AdditionalObservation> AdditionalObservation { get; set; }
    }

    public class GuideRemisionReference
    {
        [XmlElement(ElementName = "serie")]
        public string Serie { get; set; }

        [XmlElement(ElementName = "correlativo")]
        public string Correlative { get; set; }

        [XmlElement(ElementName = "tipoDocumento")]
        public string TipoDocumento { get; set; }

        [XmlElement(ElementName = "descripcionReferencia")]
        public string DescriptionReference { get; set; }
    }

    public class RelationalDocument
    {
        [XmlElement(ElementName = "tipoDocumento")]
        public string DocumentType { get; set; }

        [XmlElement(ElementName = "numero")]
        public string Number { get; set; }

        [XmlElement(ElementName = "numeroRuc")]
        public string NumberRuc { get; set; }

        [XmlElement(ElementName = "tipo")]
        public string Type { get; set; }
    }

    public class Conditions
    {
        [XmlElement(ElementName = "fechaEmision")]
        public string BroadcastDate { get; set; }

        [XmlElement(ElementName = "horaEmision")]
        public string BroadcastTime { get; set; }
    }

    public class Emisor
    {
        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }

        [XmlElement(ElementName = "entidadEmisora")]
        public string IssuingEntity { get; set; }

        [XmlElement(ElementName = "numeroAutorizacion")]
        public string AuthorizationNumber { get; set; }
    }

    public class Acquirer
    {
        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }

        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
    }

    public class Supplier
    {
        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }
    }

    public class Buyer
    {
        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }
    }

    public class DataSend
    {
        [XmlElement(ElementName = "identificadorTraslado")]
        public string TransferIdentifier { get; set; }

        [XmlElement(ElementName = "trasladoMotivo")]
        public string TransferReason { get; set; }

        [XmlElement(ElementName = "trasladoMotivoDescripcion")]
        public string TransferReasonDescription { get; set; }

        [XmlElement(ElementName = "indicadorTransbordo")]
        public string TransshipmentIndicator { get; set; }

        [XmlElement(ElementName = "indicadorTraslado")]
        public string TransferIndicator { get; set; }

        [XmlElement(ElementName = "indicadorRetorno")]
        public string ReturnIndicator { get; set; }

        [XmlElement(ElementName = "indicadorRetornoVehiculo")]
        public string VehicleReturnIndicator { get; set; }

        [XmlElement(ElementName = "indicadorTrasladoTotal")]
        public string IndicatorTransferTotal { get; set; }

        [XmlElement(ElementName = "indicadorRegistro")]
        public string IndicatorRecord { get; set; }

        [XmlElement(ElementName = "trasladoPesoBruto")]
        public string TransferGrossWeight { get; set; }

        [XmlElement(ElementName = "trasladoUnidadMedidaPesoBruto")]
        public string TransferUnitMeasureGrossWeight { get; set; }

        [XmlElement(ElementName = "diferenciaPesoBruto")]
        public string DifferenceGrossWeight { get; set; }

        [XmlElement(ElementName = "pesoBrutoCarga")]
        public string GrossCargoWeight { get; set; }

        [XmlElement(ElementName = "unidadMedidaCarga")]
        public string UnitMeasureLoad { get; set; }

        [XmlElement(ElementName = "numeroBultosPallets")]
        public string NumberBundlesPallets { get; set; }

        [XmlElement(ElementName = "numeroContenedor")]
        public string ContainerNumber { get; set; }

        [XmlElement(ElementName = "numeroPrecinto")]
        public string PrecinctNumber { get; set; }

        [XmlElement(ElementName = "numeroContenedor2")]
        public string ContainerNumber2 { get; set; }

        [XmlElement(ElementName = "numeroPrecinto2")]
        public string PrecinctNumber2 { get; set; }

        [XmlElement(ElementName = "trasladoModalidad")]
        public string TransferModality { get; set; }

        [XmlElement(ElementName = "trasladoFechaInicio")]
        public string TransferDateStart { get; set; }

        [XmlElement(ElementName = "trasladoFechaEntregaTransportista")]
        public string TransferDateDeliveryCarrier { get; set; }
    }

    public class Carrier
    {
        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "razonSocial")]
        public string BusinessName { get; set; }

        [XmlElement(ElementName = "numeroRegistro")]
        public string RegistrationNumber { get; set; }

        [XmlElement(ElementName = "entidadEmisora")]
        public string EntityEmisor { get; set; }

        [XmlElement(ElementName = "numeroAutorizacion")]
        public string NumberAutorization { get; set; }
    }

    public class XmlVehicle
    {
        [XmlElement(ElementName = "numeroPlaca")]
        public string PlateNumber { get; set; }

        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "entidadEmisora")]
        public string IssuingEntity { get; set; }

        [XmlElement(ElementName = "numeroAutorizacion")]
        public string AuthorizationNumber { get; set; }
    }

    public class XmlDriver
    {
        [XmlElement(ElementName = "tipoConductor")]
        public string TypeDriver { get; set; }

        [XmlElement(ElementName = "tipoIdentificacion")]
        public string TypeIdentification { get; set; }

        [XmlElement(ElementName = "numeroIdentificacion")]
        public string IdentificationNumber { get; set; }

        [XmlElement(ElementName = "nombreConductor")]
        public string NameDriver { get; set; }

        [XmlElement(ElementName = "apellidoConductor")]
        public string LastNameDriver { get; set; }

        [XmlElement(ElementName = "numeroLicencia")]
        public string LicenseNumber { get; set; }
    }

    public class ArrivalPointTransfer
    {
        [XmlElement(ElementName = "ubigeo")]
        public string Ubigeous { get; set; }

        [XmlElement(ElementName = "direccionCompleta")]
        public string FullAddress { get; set; }

        [XmlElement(ElementName = "numeroRuc")]
        public string RucNumber { get; set; }

        [XmlElement(ElementName = "codigo")]
        public string Code { get; set; }

        [XmlElement(ElementName = "georreferencia")]
        public GeoReference GeoReference { get; set; }
    }

    public class DeparturePointTransfer
    {
        [XmlElement(ElementName = "ubigeo")]
        public string Ubigeous { get; set; }

        [XmlElement(ElementName = "direccionCompleta")]
        public string FullAddress { get; set; }

        [XmlElement(ElementName = "numeroRuc")]
        public string RucNumber { get; set; }

        [XmlElement(ElementName = "codigo")]
        public string Code { get; set; }

        [XmlElement(ElementName = "georreferencia")]
        public GeoReference GeoReference { get; set; }
    }

    public class GeoReference
    {
        [XmlElement(ElementName = "longitud")]
        public string Longitud { get; set; }

        [XmlElement(ElementName = "latitud")]
        public string Latitude { get; set; }
    }

    public class AirportEmbar
    {
        [XmlElement(ElementName = "codigoPuerto")]
        public string PortCode { get; set; }

        [XmlElement(ElementName = "codigoAeropuerto")]
        public string AirportCode { get; set; }

        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }
    }

    public class DetailGoods
    {
        [XmlElement(ElementName = "numeroOrdenItem")]
        public int ItemOrderNumber { get; set; }

        [XmlElement(ElementName = "cantidad")]
        public decimal Quantity { get; set; }

        [XmlElement(ElementName = "unidadMedida")]
        public string UnitMeasure { get; set; }

        [XmlElement(ElementName = "descripcion")]
        public string Descripcion { get; set; }

        [XmlElement(ElementName = "codigo")]
        public string Code { get; set; }

        [XmlElement(ElementName = "codigoSunat")]
        public string CodeSunat { get; set; }

        [XmlElement(ElementName = "codigoGtin")]
        public string CodigoGtin { get; set; }

        [XmlElement(ElementName = "tributarioConcepto")]
        public string TaxConcept { get; set; }

        [XmlElement(ElementName = "codigoConcepto")]
        public string CodeConcept { get; set; }

        [XmlElement(ElementName = "subpartida")]
        public string Subheading { get; set; }

        [XmlElement(ElementName = "indicador")]
        public string Indicator { get; set; }

        [XmlElement(ElementName = "numeracion")]
        public string Numeration { get; set; }

        [XmlElement(ElementName = "numeroSerie")]
        public string SerialNumber { get; set; }
        //LOTE
        [XmlElement(ElementName = "numeroLote")]
        public string Lotnumber { get; set; }

        [XmlElement(ElementName = "fechaVencimientoLote")]
        public string ExpirationDateLot { get; set; }

        [XmlElement(ElementName = "encabezado")]
        public string Header { get; set; }

        [XmlElement(ElementName = "cuerpo")]
        public string Body { get; set; }
    }

    public class Lot
    {
        [XmlElement(ElementName = "numeroLote")]
        public string numeroLote { get; set; }
    }

    public class AdditionalObservation
    {
        [XmlElement(ElementName = "nombre")]
        public string Name { get; set; }

        [XmlElement(ElementName = "contenido")]
        public string contenido { get; set; }
    }
}

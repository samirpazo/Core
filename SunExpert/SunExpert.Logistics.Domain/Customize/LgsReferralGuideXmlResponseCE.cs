using System.Xml.Serialization;

namespace SunExpert.Logistics.Domain.Customize
{
    [XmlRoot("return")]
    public class LgsReferralGuideXmlResponseCE
    {
        [XmlElement(ElementName = "respuesta")]
        public Response Response { get; set; }
    }

    public class Response
    {
        [XmlElement(ElementName = "estado")]
        public string Status { get; set; }

        [XmlElement(ElementName = "descripcion")]
        public string Description { get; set; }
    }
}

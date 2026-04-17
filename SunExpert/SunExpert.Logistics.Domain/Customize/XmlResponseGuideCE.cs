using System.Collections.Generic;
using System.Xml.Serialization;

namespace SunExpert.Logistics.Domain.Customize
{
    [XmlRoot(ElementName = "XmlResponseGuideCE")]
    public class XmlResponseGuideCE
    {
        [XmlElement(ElementName = "ApplicationResponse")]
        public ApplicationResponse ApplicationResponse { get; set; }

    }
    [XmlRoot(ElementName = "CanonicalizationMethod")]
    public class CanonicalizationMethod
    {

        [XmlAttribute(AttributeName = "Algorithm")]
        public string Algorithm { get; set; }
    }

    [XmlRoot(ElementName = "SignatureMethod")]
    public class SignatureMethod
    {

        [XmlAttribute(AttributeName = "Algorithm")]
        public string Algorithm { get; set; }
    }

    [XmlRoot(ElementName = "Transform")]
    public class Transform
    {

        [XmlAttribute(AttributeName = "Algorithm")]
        public string Algorithm { get; set; }
    }

    [XmlRoot(ElementName = "Transforms")]
    public class Transforms
    {

        [XmlElement(ElementName = "Transform")]
        public List<Transform> Transform { get; set; }
    }

    [XmlRoot(ElementName = "DigestMethod")]
    public class DigestMethod
    {

        [XmlAttribute(AttributeName = "Algorithm")]
        public string Algorithm { get; set; }
    }

    [XmlRoot(ElementName = "Reference")]
    public class Reference
    {

        [XmlElement(ElementName = "Transforms")]
        public Transforms Transforms { get; set; }

        [XmlElement(ElementName = "DigestMethod")]
        public DigestMethod DigestMethod { get; set; }

        [XmlElement(ElementName = "DigestValue")]
        public string DigestValue { get; set; }

        [XmlAttribute(AttributeName = "URI")]
        public string URI { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "SignedInfo")]
    public class SignedInfo
    {

        [XmlElement(ElementName = "CanonicalizationMethod")]
        public CanonicalizationMethod CanonicalizationMethod { get; set; }

        [XmlElement(ElementName = "SignatureMethod")]
        public SignatureMethod SignatureMethod { get; set; }

        [XmlElement(ElementName = "Reference")]
        public Reference Reference { get; set; }
    }

    [XmlRoot(ElementName = "X509IssuerSerial")]
    public class X509IssuerSerial
    {

        [XmlElement(ElementName = "X509IssuerName")]
        public string X509IssuerName { get; set; }

        [XmlElement(ElementName = "X509SerialNumber")]
        public double X509SerialNumber { get; set; }
    }

    [XmlRoot(ElementName = "X509Data")]
    public class X509Data
    {

        [XmlElement(ElementName = "X509Certificate")]
        public string X509Certificate { get; set; }

        [XmlElement(ElementName = "X509IssuerSerial")]
        public X509IssuerSerial X509IssuerSerial { get; set; }
    }

    [XmlRoot(ElementName = "KeyInfo")]
    public class KeyInfo
    {

        [XmlElement(ElementName = "X509Data")]
        public X509Data X509Data { get; set; }
    }

    [XmlRoot(ElementName = "Signature")]
    public class Signature
    {

        [XmlElement(ElementName = "SignedInfo")]
        public SignedInfo SignedInfo { get; set; }

        [XmlElement(ElementName = "SignatureValue")]
        public string SignatureValue { get; set; }

        [XmlElement(ElementName = "KeyInfo")]
        public KeyInfo KeyInfo { get; set; }

        [XmlElement(ElementName = "Proposito")]
        public string Proposito { get; set; }

        [XmlElement(ElementName = "Revocacion")]
        public string Revocacion { get; set; }

        [XmlElement(ElementName = "TSL")]
        public string TSL { get; set; }

        [XmlElement(ElementName = "Expiracion")]
        public string Expiracion { get; set; }

        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }

        [XmlText]
        public string Text { get; set; }

        [XmlElement(ElementName = "ID")]
        public string ID { get; set; }

        [XmlElement(ElementName = "SignatoryParty")]
        public SignatoryParty SignatoryParty { get; set; }

        [XmlElement(ElementName = "DigitalSignatureAttachment")]
        public DigitalSignatureAttachment DigitalSignatureAttachment { get; set; }
    }

    [XmlRoot(ElementName = "ExtensionContent")]
    public class ExtensionContent
    {

        [XmlElement(ElementName = "Signature")]
        public Signature Signature { get; set; }
    }

    [XmlRoot(ElementName = "UBLExtension")]
    public class UBLExtension
    {

        [XmlElement(ElementName = "ExtensionContent")]
        public ExtensionContent ExtensionContent { get; set; }
    }

    [XmlRoot(ElementName = "UBLExtensions")]
    public class UBLExtensions
    {

        [XmlElement(ElementName = "UBLExtension")]
        public UBLExtension UBLExtension { get; set; }
    }

    [XmlRoot(ElementName = "PartyIdentification")]
    public class PartyIdentification
    {

        [XmlElement(ElementName = "ID")]
        public double ID { get; set; }
    }

    [XmlRoot(ElementName = "PartyName")]
    public class PartyName
    {

        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "SignatoryParty")]
    public class SignatoryParty
    {

        [XmlElement(ElementName = "PartyIdentification")]
        public PartyIdentification PartyIdentification { get; set; }

        [XmlElement(ElementName = "PartyName")]
        public PartyName PartyName { get; set; }
    }

    [XmlRoot(ElementName = "ExternalReference")]
    public class ExternalReference
    {

        [XmlElement(ElementName = "URI")]
        public string URI { get; set; }
    }

    [XmlRoot(ElementName = "DigitalSignatureAttachment")]
    public class DigitalSignatureAttachment
    {

        [XmlElement(ElementName = "ExternalReference")]
        public ExternalReference ExternalReference { get; set; }
    }

    [XmlRoot(ElementName = "SenderParty")]
    public class SenderParty
    {

        [XmlElement(ElementName = "PartyIdentification")]
        public PartyIdentification PartyIdentification { get; set; }
    }

    [XmlRoot(ElementName = "ReceiverParty")]
    public class ReceiverParty
    {

        [XmlElement(ElementName = "PartyIdentification")]
        public PartyIdentification PartyIdentification { get; set; }
    }

    [XmlRoot(ElementName = "Response")]
    public class ResponseXml
    {

        [XmlElement(ElementName = "ReferenceID")]
        public string ReferenceID { get; set; }

        [XmlElement(ElementName = "ResponseCode")]
        public int ResponseCode { get; set; }

        [XmlElement(ElementName = "Description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "DocumentReference")]
    public class DocumentReference
    {

        [XmlElement(ElementName = "ID")]
        public string ID { get; set; }

        [XmlElement(ElementName = "DocumentDescription")]
        public string DocumentDescription { get; set; }
    }

    [XmlRoot(ElementName = "RecipientParty")]
    public class RecipientParty
    {

        [XmlElement(ElementName = "PartyIdentification")]
        public PartyIdentification PartyIdentification { get; set; }
    }

    [XmlRoot(ElementName = "DocumentResponse")]
    public class DocumentResponse
    {

        //[XmlElement(ElementName = "Response")]
        //public ResponseXml Response { get; set; }

        [XmlElement(ElementName = "DocumentReference")]
        public DocumentReference DocumentReference { get; set; }

        //[XmlElement(ElementName = "RecipientParty")]
        //public RecipientParty RecipientParty { get; set; }
    }

    [XmlRoot(ElementName = "ApplicationResponse", Namespace = "urn:oasis:names:specification:ubl:schema:xsd:ApplicationResponse-2")]
    public class ApplicationResponse
    {
        //[XmlIgnore]
        //[XmlElement(ElementName = "UBLExtensions", Namespace = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2")]
        //public UBLExtensions UBLExtensions { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "UBLVersionID")]
        //public double UBLVersionID { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "CustomizationID")]
        //public double CustomizationID { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "ID")]
        //public string ID { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "IssueDate")]
        //public DateTime IssueDate { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "IssueTime")]
        //public DateTime IssueTime { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "ResponseDate")]
        //public DateTime ResponseDate { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "ResponseTime")]
        //public DateTime ResponseTime { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "Signature")]
        //public Signature Signature { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "Note")]
        //public List<string> Note { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "SenderParty")]
        //public SenderParty SenderParty { get; set; }

        //[XmlIgnore]
        //[XmlElement(ElementName = "ReceiverParty")]
        //public ReceiverParty ReceiverParty { get; set; }

        [XmlElement(ElementName = "DocumentResponse")]
        public DocumentResponse DocumentResponse { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "soap")]
        //public string Soap { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "ds")]
        //public string Ds { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "cac")]
        //public string Cac { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "cbc")]
        //public string Cbc { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "ext")]
        //public string Ext { get; set; }

        //[XmlIgnore]
        //[XmlAttribute(AttributeName = "ar")]
        //public string Ar { get; set; }

        //[XmlIgnore]
        //[XmlText]
        //public string Text { get; set; }
    }

}

using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtCustomerContact
    {
        public int CctID { get; set; }
        public string CctCustomerID { get; set; }
        public string CctCompanyAddress { get; set; }
        public string CctCompanyTax { get; set; }
        public string CctCompanyPhone { get; set; }
        public string CctCompanyFax { get; set; }
        public string CctCompanyEori { get; set; }
        public string CctCompanyIsf { get; set; }
        public string CctConsigneeName { get; set; }
        public string CctConsigneeAddress { get; set; }
        public string CctConsigneeTax { get; set; }
        public string CctConsigneePhone { get; set; }
        public string CctConsigneeFax { get; set; }
        public string CctConsigneeNameContact { get; set; }
        public string CctConsigneeEmailContact { get; set; }
        public byte TypeContactInformationPosition { get; set; }
        public string CctContactInformationName { get; set; }
        public string CctContactInformationPhone { get; set; }
        public string CctContactInformationEmail { get; set; }
        public string CctDocumentaryInformationMainContact { get; set; }
        public string CctDocumentaryInformationAddress { get; set; }
        public string CctDocumentaryInformationTax { get; set; }
        public string CctDocumentaryInformationPhone { get; set; }
        public string CctDocumentaryInformationEmail { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }


        public virtual List<ExtCustomerContactEmail> ExtCustomerContactEmails { get; set; }
        public virtual List<ExtCustomerContactNotification> ExtCustomerContactNotifications { get; set; }
    }
}

using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentHistoryCE
    {
        public int EadID { get; set; }
        public int EanID { get; set; }
        public int CgeID { get; set; }
        public byte AsgSecStatus { get; set; }
        public int? NtpID { get; set; }
        public int? EanArea { get; set; }
        public int? EanZone { get; set; }
        public string EanNumAnydesk { get; set; }
        public string EanPassword { get; set; }
        public string EanHostName { get; set; }
        public string EanObservation { get; set; }
        public DateTime? EanDateFrom { get; set; }
        public DateTime? EanDateUntil { get; set; }
        public byte EanStatus { get; set; }
        public byte CgeTypeAssigns { get; set; }
        public string CgeTypeAssignsName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string UsrCreateName { get; set; }
        public string UsrCreatePrsDocumentNumber { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }



    }
}

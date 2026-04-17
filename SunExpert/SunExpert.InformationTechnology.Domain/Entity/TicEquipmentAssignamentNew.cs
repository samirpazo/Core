using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentAssignamentNew
    {
        public int EanID { get; set; }
        public int? NtpID { get; set; }
        public int? EanArea { get; set; }
        public int? EanZone { get; set; }
        public string EanNumAnydesk { get; set; }
        public string EanPassword { get; set; }
        public string EanUserName { get; set; }
        public string EanHostName { get; set; }
        public string EanObservation { get; set; }
        public DateTime? EanDateFrom { get; set; }
        public DateTime? EanDateUntil { get; set; }
        public byte EanTypeAssigns { get; set; }
        public byte? EanStatus { get; set; }

        public string EanPhotoAssign { get; set; }
        public string EanPhotoDevolution { get; set; }

        public string EanSignatureUserAssign { get; set; }
        public string EanFingerPrintUserAssign { get; set; }
        public string EanSignatureUserDevolution { get; set; }
        public string EanFingerPrintUserDevolution { get; set; }

        public string EanSignatureResponsibleAssign { get; set; }
        public string EanFingerPrintResponsibleAssign { get; set; }
        public string EanSignatureResponsibleDevolution { get; set; }
        public string EanFingerPrintResponsibleDevolution { get; set; }
        public string EanTextObservationDevolution { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual List<TicEquipmentAssignamentNewDetail> ItemsDetail { get; set; }
    }
}

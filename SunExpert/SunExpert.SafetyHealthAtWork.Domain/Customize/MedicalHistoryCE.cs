using System;

namespace SunExpert.SafetyHealthAtWork.Domain
{
    public class MedicalHistoryCE
    {
        public int? NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int? MevID { get; set; }
        public int PrsID { get; set; }
        public string NtpFullName { get; set; }
        public byte? TypeSex { get; set; }
        public string TypeSexText { get; set; }
        public int? NtpAge { get; set; }
        public byte? MevStatus { get; set; }
        public string MevStatusName { get; set; }
        public string MevStatusColor{ get; set; }

        public string NtpTelephone { get; set; }

        public DateTime? NtpBirthDate { get; set; }

        public string MevDocumentNumber { get; set; }
        public DateTime? MevDate { get; set; }
        //tiempo
        public string MevTime { get; set; }
        public int? UsrMedicID { get; set; }

        public string AreName { get; set; }
        
    
    }
}

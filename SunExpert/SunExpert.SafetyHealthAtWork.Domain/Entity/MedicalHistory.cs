using System;

namespace SunExpert.SafetyHealthAtWork.Domain
{
    public class MedicalHistory
    {
        public int MhiID { get; set; }
        public int NtpID { get; set; }
        public int MevID { get; set; }
        public int WkmID { get; set; }
        public byte SecStatus { get; set; }


        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //public virtual MedicalEvaluation MedicalEvaluation { get; set; }
    }
}

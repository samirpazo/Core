using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVaccine
    {
        public Nullable<int> WkrID { get; set; }
        public int VacID { get; set; }
        public byte TypeVaccine { get; set; }
        public byte TypeDose { get; set; }
        public string VacDescription { get; set; }
        public string VacAttach1 { get; set; }
        public DateTime? VacDate { get; set; }
        public int? NtpID { get; set; }
        public int? CtmID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime? VacDateEmitionDni { get; set; }
        public DateTime? VacDateEndDni { get; set; }


    }
}

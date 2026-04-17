using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public partial class HmnVaccineCE
    {
        public int VacID { get; set; }
        public byte? TypeVaccine { get; set; }
        public byte TypeDose { get; set; }
        public Nullable<int> WkrID { get; set; }
        public int NtpID { get; set; }
        public Nullable<int> CtmID { get; set; }
        public string VacDescription { get; set; }
        public string VacAttach1 { get; set; }
        public DateTime? VacDate { get; set; }
        public byte SecStatus { get; set; }
        public string WkrName { get; set; }
        public string PstName { get; set; }
        public string CmpName { get; set; }
        public byte WkrAge { get; set; }
        public string TypeVaccineText { get; set; }
        public string TypeDoseText { get; set; }
        //filter
        public string PstPositionBoss { get; set; }
        public string Boss { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string Comentary { get; set; }

        public int TypePayroll { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public DateTime? VacDateEmitionDni { get; set; }
        public DateTime? VacDateEndDni { get; set; }

    }
}

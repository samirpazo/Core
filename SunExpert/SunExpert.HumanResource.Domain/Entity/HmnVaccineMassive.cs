using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVaccineMassive
    {
        public int VacID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte TypeVaccine { get; set; }
        public byte TypeDose { get; set; }
        public string VacDescription { get; set; }
        public DateTime? VacDate { get; set; }
        public DateTime? VacDateEmitionDni { get; set; }
        public DateTime? VacDateEndDni { get; set; }
        public int UsrCreateID { get; set; }
    }
}

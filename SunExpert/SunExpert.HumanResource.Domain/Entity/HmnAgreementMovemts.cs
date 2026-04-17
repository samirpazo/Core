using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnAgreementMovemts
    {
        public int AmsID { get; set; }
        public int AgtID { get; set; }
        public int? AmsChildrenQuantity { get; set; }
        public byte? TypeAms { get; set; }
        public DateTime? AmsBeginDate { get; set; }
        public DateTime? AmsEndDate { get; set; }
        public DateTime? AmsTerminationDate { get; set; }
        public int? AmsMaximunDay { get; set; }
        public string AmsSalary { get; set; }
        public DateTime? AmsAdmissionDate { get; set; }
        public byte? AmsStatus { get; set; }
        public int WkrID { get; set; }
        public byte? TypePayroll { get; set; }
        public int? AreID { get; set; }
        public int? CceID { get; set; }
        public byte? TypeCategory { get; set; }
        public int? CmpID { get; set; }
        public int? GngID { get; set; }
        public int? BslID { get; set; }
        public byte? TypeSituation { get; set; }
        public byte? TypeSpecialSituation { get; set; }
        public byte? TypeCivilStatus { get; set; }
        public byte? TypeWorker { get; set; }
        public byte? TypeLaborRegime { get; set; }
        public byte? TypeOccupationalCategory { get; set; }
        public int? LveID { get; set; }
        public int? PstID { get; set; }
        public int? PrnID { get; set; }
        public byte? TypeContract { get; set; }
        public byte? TypeTermination { get; set; }
        public int? AmsRenovation { get; set; }
        public int? RqpID { get; set; }
        public byte? TypeTurno { get; set; }
        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }

        public byte? AmsMonthsProbation { get; set; }
        public string AmsServiceDescription { get; set; }
        public byte? AgtStatus { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnAgreement HmnAgreement { get; set; }
        public virtual HmnWorkert HmnWorkert { get; set; }
    }

}

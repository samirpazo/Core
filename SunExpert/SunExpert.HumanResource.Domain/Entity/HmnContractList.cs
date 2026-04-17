using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractList
    {
        public int AmsID { get; set; }
        public int AgtID { get; set; }
        public string TypePayrollName { get; set; }
        public string AreName { get; set; }
        public string CceName { get; set; }
        public string PstName { get; set; }
        public string GngName { get; set; }
        public string BslName { get; set; }
        public string CmpName { get; set; }
        public string TypeCategoryName { get; set; }
        public string TypeContractName { get; set; }
        public string TypeWorkerName { get; set; }
        public string TypeLaborRegimeName { get; set; }
        public string TypeOccupationalCategoryName { get; set; }
        public string PrnDescription { get; set; }
        public string LveDescription { get; set; }
        public string TypeCivilStatusName { get; set; }
        public string TypeSituationName { get; set; }
        public string TypeSpecialSituationName { get; set; }
        public int? AmsChildrenQuantity { get; set; }
        public string AmsStatusName { get; set; }
        public string TypeTurnoName { get; set; }
        public DateTime? AmsAdmissionDate { get; set; }
        public DateTime? AmsBeginDate { get; set; }
        public DateTime? AmsEndDate { get; set; }
        public int? AmsMaximunDay { get; set; }
        public string TypeTerminationName { get; set; }
        public DateTime? AmsTerminationDate { get; set; }
        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }
        public byte? SecStatus { get; set; }
        public string TypeAmsName { get; set; }
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public int? WrkID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }

    }
}

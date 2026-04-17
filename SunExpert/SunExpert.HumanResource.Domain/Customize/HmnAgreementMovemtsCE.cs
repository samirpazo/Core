using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnAgreementMovemtsCE
    {
        public int AmsID { get; set; }
        public int AgtID { get; set; }
        public string AmsServiceDescription { get; set; }
        public byte? AmsMonthsProbation { get; set; }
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
        public string AmsStatusName { get; set; }
        public string TypeTurnoName { get; set; }
        public string TypeTerminationName { get; set; }
        public string TypeAmsName { get; set; }       
        public string AgtStatusName { get; set; }       
        
        public string AmsMaximunDayName { get; set; }        
        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public byte? AgtStatus { get; set; }



        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual HmnAgreementCE AgreementCE { get; set; }
    }
}

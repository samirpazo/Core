using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public class GenPositionCE
    {
        public int PstID { get; set; }
        public string LbrID { get; set; }
        public byte? TypeLaborRegime { get; set; }
        public string LaborRegimeText { get; set; }
        public string PstName { get; set; }
        public byte TypeLevel { get; set; }
        public byte? PstMedical { get; set; }
        public byte? TypePosition { get; set; }
        public string PstObjective { get; set; }
        public int? PstOrder { get; set; }
        public byte? PstIsAsistent { get; set; }
        public byte? PstIsBascCritic { get; set; }
        public string PstIsBascCriticName { get; set; }
        public string PstAbbreviation { get; set; }
        public byte SecStatus { get; set; }
        public byte? PstIsPermanent { get; set; }
        public byte? PstStatus { get; set; }
        public int? PstScireID { get; set; }
        public int id { get; set; }
        public byte? OrgJump { get; set; }
        public string manager_id = "0";
        public bool showChildren = true;
        public byte isStaff { get; set; }
        public string name { get; set; }
        public string Area { get; set; }
        public int? AreID { get; set; }
        public byte PstIsBascCriticSST { get; set; }
        public byte TypeOrgLevel { get; set; }
        public byte PstFunctionalGroup { get; set; }
        public byte? PstDeparment { get; set; }
        public string DepartmentText { get; set; }
        public string PstIsBascCriticSSTName { get; set; }
        public string Supervise { get; set; }
        public string UserReport { get; set; }
        public List<GenPositionCE> children { get; set; }
        public GenPositionCE[] people { get; set; }
        public GenPositionCE parent { get; set; }
        public GenPositionCE[] assignments { get; set; }
        public byte[] PstImagen { get; set; }
        public Nullable<byte> OrgIsAsistent { get; set; }
        public int? OrgID { get; set; }

        public string Workers { get; set; }
        public Nullable<int> PstCodeSunat { get; set; }

        public int? UsrID { get; set; }
        public int? IsAdmin { get; set; }
        public int? PstObservationAmount { get; set; }
        public byte? PstObservation { get; set; }
        public string PstObservationsName { get; set; }

        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public int Level { get; set; }
        public bool? IsReportProfile { get; set; }
        public byte TypeCritic { get; set; }
        public string TypeCriticName { get; set; }
        public string TypeCriticDescription { get; set; }
        public byte TypeWorker { get; set; }
        public String SecUpdate { get; set; }
        public int? TypePayroll { get; set; }
        public List<GenPositionReportCE> ReportsList { get; set; }
        public List<GenPositionFunctionCE> FunctionsList { get; set; }
        public List<GenPositionProfileCE> AcademicTrainingList { get; set; }
        public List<GenPositionProfileCE> CompetitionsList { get; set; }
        public List<GenPositionProfileCE> ExperienceList { get; set; }
        public List<GenPositionProfileCE> ComplementaryList { get; set; }
        public List<GenPositionIndicatorCE> IndicatorsList { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public int? PstParentID { get; set; }
        public string PstParentName { get; set; }
        public byte? TypeHierarchicalLevel { get; set; }//cambiar a byte?
        public int HlvID { get; set; }
        public int OgrID { get; set; }
        public string OccupationalGroup { get; set; }
        public string IsMedical { get; set; }
        public string IsPermanent { get; set; }
        public string TypePositionName { get; set; }
        public string StatusName { get; set; }
        public string OrgLevelValue { get; set; }
        public string AreName { get; set; }
        public string SubAreName { get; set; }
        public string DepartmentName { get; set; }
        public bool? PstIsConfidence { get; set; } = false;
        public bool? PstIsAuditable { get; set; } = true;
        public List<GenPositionCE> ListHierarchyLevel { get; set; }
        public List<GenServiceResponsabilityCE> ListResponsabilities { get; set; }
        public string HlvCode { get; set; }
        public string OgrCode { get; set; }

        public byte HighCritical { get; set; }
        public byte MediumCritical { get; set; }
        public byte LowCritical { get; set; }
        public byte HighRisk { get; set; }
        public byte MediumRisk { get; set; }
        public byte LowRisk { get; set; }


    }
}

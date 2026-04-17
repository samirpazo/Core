using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnCandidateInterviewResponseCE
    {
        public int CirID { get; set; }
        public int CprID { get; set; }
        public string ColumnName { get; set; }
        public string Value { get; set; }
        public int? UsrInterviewerID { get; set; }
        public DateTime? InterviewDate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }

        // Customized fields
        public string UsrInterviewerName { get; set; }
        public string UsrCreateName { get; set; }


        //campos agregados para el proceso de aprobaci�n del cliente interno -> preguntas de la definicion de entrevista preliminar
        public string PrsDocumentNumber { get; set; }
        public string CandidateName { get; set; }
        public byte Age { get; set; }
        public string CurrentResidence { get; set; }
        public string ChangeResidence { get; set; }
        public string Availability { get; set; }
        public string Working { get; set; }
        public string ProminentCompanies { get; set; }
        public string Experience { get; set; }
        public string ReferenceContact { get; set; }
        public string ProfessionalProfile { get; set; }
        public string EssentialCriterion { get; set; }
        public string ExperienceDescription { get; set; }
        public string CurrentSalary { get; set; }
        public string SalaryExpectation { get; set; }

        // Campos para listado general por responsable
        public int RprID { get; set; }
        public int? PstResponsibleID { get; set; }
        public string AppliedPosition { get; set; }
        public string AreaName { get; set; }
        public string ResponsiblePosition { get; set; }
        public string FileKeyCV { get; set; }

        public string CurrentStageName { get; set; }
        public string CprStatusName { get; set; }
    }
}

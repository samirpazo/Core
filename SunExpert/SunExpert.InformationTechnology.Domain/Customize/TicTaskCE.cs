using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicTaskCE
    {
        public int? TskID { get; set; }
        public int? PrjID { get; set; }
        public int? StrID { get; set; }
        public int? TshID { get; set; }
        public string TskTitle { get; set; }
        public string TskDescription { get; set; }
        public int? PrsID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public int? TkpID { get; set; }
        public string AreName { get; set; }
        public string TypeClasificationName { get; set; }
        public string FilePath { get; set; }
        public string FilePathName { get; set; }
        public byte? TypeClasification { get; set; }
        public byte? TskStatus { get; set; }
        public DateTime? TskDateTraslate { get; set; }
        public int? PrsIDTraslate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? TpoID { get; set; }
        public string TargetName { get; set; }
        public string TskStatusName { get; set; }
        public string TskStatusColor { get; set; }
        public string WorkerName { get; set; }
        public DateTime? TskDateBegin { get; set; }
        public string TskDateBeginName { get; set; }
        public DateTime? TskDateEnd { get; set; }
        public string TskDateEndName { get; set; }
        public int? xTipoProcess { get; set; }
        public string TskReasonTraslate { get; set; }
        public byte? TskPaused { get; set; }
        public byte? TskPriority { get; set; }
        public string TskPriorityName { get; set; }
        public string TskPriorityColor { get; set; }
        public DateTime? TskDate { get; set; }
        public string TskDateName { get; set; }

        //tickets por mes dashboard
        public int? TicketsByMonth { get; set; }
        public int? TicketsOpen { get; set; }

        //tickets por responsable
        public int? TskQuantity { get; set; }
        public string TskResponsible { get; set; }

        //tickets de los ultimos meses
        public string TskMonthName { get; set; }

        public byte? TypeTask { get; set; }
        public byte? SecStatus { get; set; }
        public string NameTypeTask { get; set; }
        //Summary
        public int? ProgramadaTo { get; set; }
        public int? ProgramadaPen { get; set; }
        public int? ProgramadaFin { get; set; }
        public int? NoProgramadaTo { get; set; }
        public int? NoProgramadaPen { get; set; }
        public int? NoProgramadaFin { get; set; }
        public string TkpTitle { get; set; }
        public string ItemsDetail { get; set; }
        public string ElapsedTime { get; set; }

        public string PstName { get; set; }
        public DateTime? SecCreate { get; set; }
        public byte? TskCriticality { get; set; }
        public DateTime? TskRequestDate { get; set; }
        public string AreNameTask { get; set; }
        public int? AreIDTask { get; set; }
        public string TskCriticalityName { get; set; }
        public string TskCriticalityColor { get; set; }
        public int? PrsIDAttended { get; set; }
        public string NtpFullNameAttended { get; set; }
        public string PrsDocumentNumberAttended { get; set; }
        public TimeSpan? TskTimeRequired { get; set; }
        public TimeSpan? TskDuration { get; set; }
        public byte? TskValidateRequiredTime { get; set; }

        public int? TspID { get; set; }
        public int? TskParentID { get; set; }
        public decimal? TskStoryPoints { get; set; }
        public string PemEmailPrsAttended { get; set; }
        public byte? TskComplexity { get; set; }
        public string TskComplexityName { get; set; }
       
    }
}

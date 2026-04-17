using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnWorkerCE
    {


        public int HacID { get; set; }
        public byte HacChildrenQuantity { get; set; }
        public DateTime CtrAdmissionDate { get; set; }
        public DateTime HacDocumentReceptionDate { get; set; }
        public DateTime HacPayDate { get; set; }
        // Persona
        public int PrsID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrsFullName { get; set; }
        public byte TypeDocumentPerson { get; set; }
        public string TypeDocumentPersonText { get; set; }

        public int WkrID { get; set; }
        public int CtrStatus { get; set; }

        public byte TypeSex { get; set; }
        public string TypeSexText { get; set; }
        public byte SecStatus { get; set; }
        public string HacObservation { get; set; }
        public string WkrName { get; set; }
        public int ChildrenQuantity { get; set; }
        public byte HadException { get; set; }
        public byte HadHaveDocument { get; set; }
        public byte HadStatus { get; set; }
        public string HadObservationApproval { get; set; }
        public string HadObservation { get; set; }
        //Tabla Area
        public int AreID { get; set; }
        public string AreName { get; set; }
        //Tabla Position
        public int PstID { get; set; }
        public string PstName { get; set; }
        //Tabla Movimiento Contrato
        public int CtmID { get; set; }
        //Tabla Contract
        public int CtrID { get; set; }
        public DateTime CtrBeginDate { get; set; }
        public byte TypePayroll { get; set; }
        public string TypePayrollText { get; set; }
        public string TypeSituationName { get; set; }
        //Table Shedule
        public int ShdID { get; set; }
        public DateTime ShdDateBegin { get; set; }
        public DateTime ShdDateEnd { get; set; }
        public string ShdName { get; set; }
        public string ShdDayName { get; set; }
        public String ShdEntry { get; set; }
        public String ShdDeparture { get; set; }
        public String ShdTime { get; set; }
        public int ShdWorkerID { get; set; }

        //natural persona
        public int NtpID { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public DateTime NtpBirthDate { get; set; }

        //  public byte TypeLevel { get; set; }
        public byte NtpAge { get; set; }
        public string MacMail { get; set; }



    }
}

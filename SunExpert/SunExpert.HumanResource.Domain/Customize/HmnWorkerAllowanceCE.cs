using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnWorkerAllowanceCE
    {
        public int WacID { get; set; }
        public int WkrID { get; set; }
        public int CtrID { get; set; }
        public int NtpID { get; set; }
        public string WacBullotNumber { get; set; }
        public byte TypeWorkerAllowance { get; set; }
        public string TypeWorkerAllowanceText { get; set; }
        public string WacFileNumber { get; set; }
        public string WkrName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public System.DateTime? WacBeginDate { get; set; }
        public System.DateTime? WacEndDate { get; set; }
        public int WacTotalDays { get; set; }
        public int WacTotalHours { get; set; }
        public Nullable<byte> TypeGroup { get; set; }
        public byte TypeIncident { get; set; }
        public string TypeIncidentText { get; set; }
        public byte SecStatus { get; set; }
        public string WacObservation { get; set; }
        public int TypePayroll { get; set; }
        public byte WacStatus { get; set; }

        //medic rest
        public int MdrID { get; set; }
        public byte TypeDeduct { get; set; }
        public string MdrDiagnosis { get; set; }
        public byte TypeMedicalCertificate { get; set; }
        public string MdrCertificateNumber { get; set; }
        public string MdrObservation { get; set; }
        public string MdrTreatingDoctor { get; set; }
        public string MdrCodDoctor { get; set; }

        public int CtrStatus { get; set; }
        public Byte IsInBlackList { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public byte? TypeSex { get; set; }
        public string PrsObservation { get; set; }
        public int? Everybody { get; set; }




    }
}

using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnAdmonitionCE
    {
        public int AdmID { get; set; }
        public byte? TypeDocument { get; set; }

        public string TypeDocumentText { get; set; }
        public string AdmDocumentNumber { get; set; }
        public int? WkrID { get; set; }
        public int? NtpID { get; set; }
        public int? CtmID { get; set; }
        public int? AreID { get; set; }
        public byte? TypeAdmonition { get; set; }
        public string AdmObservation { get; set; }
        public string AdmReason { get; set; }
        public System.DateTime AdmDate { get; set; }
        public System.DateTime AdmDateLarge { get; set; }
        public System.DateTime AdmDateStart { get; set; }
        public System.DateTime AdmDateFinish { get; set; }
        public int? UsrID { get; set; }
        public int? PstUserID { get; set; }
        public byte? SecStatus { get; set; }
        public int? TypePayroll { get; set; }

        public string TypeAdmonitionText { get; set; }
        public string WkrName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public string CmpName { get; set; }
        public string TypeAdmonitionName { get; set; }

        //filter
        public string PstPositionBoss { get; set; }
        public string Boss { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string Comentary { get; set; }

        public string TypeLivelihoodText { get; set; }
        public byte? TypeLivelihood { get; set; }
        public int? CtrStatus { get; set; }

        public string BiometricDevices { get; set; }
        public byte? AdmStatus { get; set; }

        public List<HmnBiometricEquipment> BiometricEquipments { get; set; }

        public byte? IsWeekly { get; set; }
    }
}

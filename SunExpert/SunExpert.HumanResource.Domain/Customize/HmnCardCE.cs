using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnCardCE
    {
        public int? CrdID { get; set; }
        public byte? TypeCard { get; set; }

        public string CrdDocumentNumber { get; set; }
        public byte? CrdVersion { get; set; }
        public byte? TypeCode { get; set; }
        public int? NtpID { get; set; }
        public int? CtmID { get; set; }
        public int? CtrID { get; set; }
        public DateTime? CrdAssignmentDate { get; set; }
        public int? UsrAssignmentID { get; set; }
        public DateTime? CrdDate { get; set; }
        public byte? CrdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public string CrdCode { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? PayrollID { get; set; }
        public int? AreID { get; set; }



        public string WorkerName { get; set; }
        public string PrsDocumentNumber { get; set; }

        public string Information { get; set; }
        public string TypePersonDocumentText { get; set; }
        public string Company { get; set; }
        public string TelephoneOne { get; set; }
        public string TelephoneTwo { get; set; }
        public string WebSite { get; set; }
        public string AddressCompany { get; set; }
        public string WorkerPhoto { get; set; }
        public string NtpEmail { get; set; }


        public string NtpName { get; set; }
        public string NtpSurname { get; set; }
        public string AreName { get; set; }
        public string CmpName { get; set; }
        public string PstName { get; set; }
        public byte? TypeSituation { get; set; }
        public byte? TypePersonDocument { get; set; }

        public byte[] QRCode { get; set; }
        public byte[] photo { get; set; }

    }
}

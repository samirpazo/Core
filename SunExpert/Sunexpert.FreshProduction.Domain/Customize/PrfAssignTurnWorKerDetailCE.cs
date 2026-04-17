using System;


namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfAssignTurnWorKerDetailCE
    {
        public int AgdID { get; set; }
        public int? TrnID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public string NtpNameFull { get; set; }
        public DateTime? AgdBeginDate { get; set; }
        public DateTime? AgdEndDate { get; set; }
        public int? AtaID { get; set; }
        public int? TypeShip { get; set; }
        public int? AreID { get; set; }
        public string AtaName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int? AdwNumberLabel { get; set; } //Cantidad de etiquetas - el ultimo registro
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }


        //public int? TrnID { get; set; }
        //public int? AtaID { get; set; }
        //public string AtaDescription { get; set; }
        //public int? AgdID { get; set; }
        //public int WkrID { get; set; }
        //public string PrsDocumentNumber { get; set; }
        //public string WkrName { get; set; }


    }
}


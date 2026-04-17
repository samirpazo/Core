using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfAssignTurnWorKerDetail
    {
        public int AgdID { get; set; }
        public int NtpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int TrnID { get; set; }
        public byte? TypeAre { get; set; }
        public byte TypeShip { get; set; }
        public int? AtaID { get; set; }
        public string AgdTransfer { get; set; }

        public DateTime? AgdBeginDate { get; set; }
        public DateTime? AgdEndDate { get; set; }

        public byte AgtStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public int? AgdIDOLD { get; set; }



        //public string WkrID { get; set; }

        //public DateTime? SecCreate { get; set; }
        //public int UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }


    }
}


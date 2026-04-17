using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCountingBoxesPresentationCE
    {

        public int CbpID { get; set; }
        public int? SppID { get; set; }
        public int? TrpID { get; set; }
        public int ShiID { get; set; }
        public string CbpCode { get; set; }
        public string CbpNumberDocument { get; set; }
        public string CbpBalerPaternal { get; set; }
        public string CbpBalerMaternal { get; set; }
        public string CbpBalerName { get; set; }
        public string CbpWeight { get; set; }
        public string Cbpbaler { get; set; }
        public int CbpBoxNumber { get; set; }
        public byte? SecStatus { get; set; }
        public byte? LinePacking { get; set; }
        public byte? TypeView { get; set; }

        public byte? TypeDestiny { get; set; }
        public byte? TypeLine { get; set; }
        public byte? TypeBelt { get; set; }
        public byte? TypeTurn { get; set; }
        public byte? TypeCaliber { get; set; }

        public DateTime? CbpBeginDate { get; set; }

        public string NtpFullName { get; set; }
        public string TypeLineName { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypeBeltName { get; set; }
        public string TypeCaliberName { get; set; }
        public DateTime? SecCreate { get; set; }

        public int PrcID { get; set; } // ID de Presentacion Config
        public string CbpRanking { get; set; }
        public string StartHour { get; set; }
        public string EndHour { get; set; }
        public virtual List<PrfCountingBoxesPresentationCE> details { get; set; }


    }
}

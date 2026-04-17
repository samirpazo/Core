using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesOutProcessCE
    {
        public int PlpID { get; set; }
        public int? PloID { get; set; }
        public int? PlpStatus { get; set; }
        public byte? TypeTurn { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? PlpdateProcess { get; set; }
        public DateTime? PlpEndDateProcess { get; set; }

        public string PloDescription { get; set; }
        public byte? PloStatus { get; set; }
        public int? TrnID { get; set; }
        public int? PggID { get; set; }
        public List<FrzPackingSealersBagProccessCE> ListSealers;
        public int? TypeCrop { get; set; }
        public int? numberPerson { get; set; }
        public virtual List<FrzPackingResponsibleLinesDetail> FrzPackingResponsibleLinesDetail { get; set; }
        public int? NtpID { get; set; }
    }
}

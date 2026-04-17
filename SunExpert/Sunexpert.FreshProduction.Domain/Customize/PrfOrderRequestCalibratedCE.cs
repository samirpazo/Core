using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfOrderRequestCalibratedCE
    {
        public int OrcID { get; set; }
        public int? OrcAmountJaba { get; set; }
        public DateTime? OrcDate { get; set; }
        public byte? OrcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeArea { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeAreaName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? OrcInProcess { get; set; }


        //filtros
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }

        public virtual List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetailCEs { get; set; }
    }
}

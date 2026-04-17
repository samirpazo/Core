using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfOrderRequestCalibrated
    {
        public int OrcID { get; set; }
        public byte TypeArea { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte TypeCaliber { get; set; }
        public int OrcAmountJaba { get; set; }
        public DateTime OrcDate { get; set; }
        public byte OrcStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public byte? OrcInProcess { get; set; }

        public virtual List<PrfOrderRequestCalibratedDetail> itemsDetails { get; set; }
    }
}

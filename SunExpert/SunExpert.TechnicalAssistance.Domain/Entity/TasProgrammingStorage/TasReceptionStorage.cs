using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionStorage
    {

        public int RseID { get; set; }
        public int PseID { get; set; }
        public int FltID { get; set; }
        public string RseNumberGuide { get; set; }
        public string RseNumberGuideCarrier { get; set; }
        public DateTime RseDateReception { get; set; }

        public string TptEnrollment { get; set; }
        public string TptDriverName { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<TasReceptionStorageDetail> itemsDetail { get; set; }

    }
}

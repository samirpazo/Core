using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class SlsBoarningScheduleCE
    {
        public int BosID { get; set; }
        public byte? TypeTransport { get; set; } // añadido 10/12/2021 - karen
        public string TypeTransportText { get; set; } // añadido 10/12/2021 - karen        
        public DateTime? BosDate { get; set; }
        public string VrtName { get; set; }
        public int VrtID { get; set; }
        public DateTime? BosOVDate { get; set; }
        public int BosOV { get; set; }
        public string CliCode { get; set; }
        public int? BosTemperature { get; set; }
        public byte? TypeProcess { get; set; }
        public string TypeProcessText { get; set; }
        public DateTime? BosUploadDate { get; set; }
        public int? TcID { get; set; }
        public string TcDescription { get; set; }
        public int? BosPriority { get; set; }
        public byte? BosStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        public virtual List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail { get; set; }

    }
}

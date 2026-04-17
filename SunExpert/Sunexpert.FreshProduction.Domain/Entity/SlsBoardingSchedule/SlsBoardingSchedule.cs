using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class SlsBoardingSchedule
    {

        public int BosID { get; set; }
        public byte? TypeTransport { get; set; } // añadido 10/12/2021 - Karen 
                                                 //  public string TypeTransport { get; set; } // añadido 10/12/2021 - Karen 
        public DateTime? BosDate { get; set; }      // fecha de embarque
        public DateTime? BosOVDate { get; set; }        // fecha de ordende venta
        public int BosOV { get; set; }          // Numero de orden de venta
        public int VrtID { get; set; }
        public string CliCode { get; set; }
        public int BosTemperature { get; set; }
        public byte? TypeProcess { get; set; }
        public DateTime? BosUploadDate { get; set; }        // fecha de carga
        public int TcID { get; set; }
        public byte? BosPriority { get; set; }
        public byte? BosStatus { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public int SecUpdate { get; set; }
        public virtual List<SlsBoarningScheduleDetail> SlsBoarningScheduleDetail { get; set; }
    }
}

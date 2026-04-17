using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayette
    {
        public int LytID { get; set; }
        public byte? LytLineProcess { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? TypeCrop { get; set; }
        public int VrtID { get; set; }
        public DateTime? LytDateLayetteProcess { get; set; }
        public DateTime? LytLayetteDateHour { get; set; }
        public int TypeLayetteNumber { get; set; }
        public byte TypeFrontLayyete { get; set; }
        public byte TypeTimeHidro { get; set; }
        public byte TypeState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual List<PrfLayetteDetail> itemsDetail { get; set; }
    }
}

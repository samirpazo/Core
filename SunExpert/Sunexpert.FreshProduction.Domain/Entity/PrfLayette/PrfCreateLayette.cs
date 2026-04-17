using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfCreateLayette
    {
        public int LayID { get; set; }
        public string LayNumberProcess { get; set; }
        public byte LayNumberLayette { get; set; }
        public int LpcID { get; set; }
        public byte TypeFrontLayette { get; set; }
        public byte TypeTime { get; set; }
        public string LayObservation { get; set; }
        public int? LayRow { get; set; }
        public int? LayColumn { get; set; }
        public byte? LayStatus { get; set; }
        public byte? TypeCoolingStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual List<PrfCreateLayetteDetail> CreateLayetteDetail { get; set; }
    }
}
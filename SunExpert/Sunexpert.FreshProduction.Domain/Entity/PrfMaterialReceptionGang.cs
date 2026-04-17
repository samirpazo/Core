using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfMaterialReceptionGang
    {
        public int MrgID { get; set; }
        public int MarID { get; set; }
        public DateTime? MrgDate { get; set; }
        public byte Secstatus { get; set; }
        public int GngID { get; set; }
        public int HvsID { get; set; }
        public int RcsID { get; set; }
        public int FrmID { get; set; }
        public int SpvID { get; set; }

        public int MrgQuantityHarvester { get; set; }
        public int MrgQuantityEstimate { get; set; }
        public int MrgQuantityReal { get; set; }

        public virtual PrfMaterialReception PrfMaterialReception { get; set; }


    }
}

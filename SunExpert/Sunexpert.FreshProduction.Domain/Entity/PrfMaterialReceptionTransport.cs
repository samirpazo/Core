using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfMaterialReceptionTransport
    {
        public int MrtID { get; set; }
        public int MarID { get; set; }
        public DateTime? MrtDate { get; set; }
        public byte Secstatus { get; set; }
        public int TptId { get; set; }
        public int HvsID { get; set; }
        public int RcsID { get; set; }
        public string MrtEnrollment { get; set; }
        public string MrtVehicle { get; set; }
        public string MrtDriver { get; set; }

        public int MrtQuantityHarvester { get; set; }
        public int MrtTon { get; set; }
        public byte TypeLoad { get; set; }

        public PrfMaterialReception PrfMaterialReception { get; set; }


    }
}

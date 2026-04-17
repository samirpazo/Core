using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzBoardingChamber
    {
        public int? FbcID { get; set; }
        public int? ExpID { get; set; }
        public int? VrtID { get; set; }
        public int? FbcQuantityBox { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? FbcExit { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public byte TypeChamber { get; set; }
        public byte TypeChamberPosition { get; set; }

        public decimal? FbcNetWeight { get; set; }
        public decimal? FbcGrossWeight { get; set; }
        public decimal? FbcDestareWeight { get; set; }
        public byte? TypePresentationBox { get; set; }
        public string FbcObservations { get; set; }
    }
}

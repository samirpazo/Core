using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedSupply
    {

        public int LcsID { get; set; }
        public int RcfID { get; set; }
        public byte TypeCalibrator { get; set; }
        public byte TypeReception { get; set; }
        public byte TypeTub { get; set; }
        public int LcsAmountSupply { get; set; }
        public TimeSpan LcsHourInitial { get; set; }
        public TimeSpan? LcsHourFinal { get; set; }
        public DateTime LcsDate { get; set; }

        //Adicionales
        public int WpbID { get; set; }
        public int WpbNumberPallet { get; set; }
        public int FltID { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public int VrtID { get; set; }
        public byte TypeOrigin { get; set; }
        public byte LcsState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public byte LcsFlag { get; set; }
    }
}

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSampleQualityBrixCE
    {
        /* RcfGngID: this.objForeman.RcfGngID,
                         SquObservationBrix: this.SquObservationBrix
          */
        public int RcfID { get; set; }
        public int NtpIDForeman { get; set; }
        public string SquObservationBrix { get; set; }
        public int UsrCreateId { get; set; }
    }
}

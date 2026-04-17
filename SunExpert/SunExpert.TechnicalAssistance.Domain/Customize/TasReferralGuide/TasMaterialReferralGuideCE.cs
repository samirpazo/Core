using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Customize.TasReferralGuide
{
    public class TasMaterialReferralGuideCE
    {
        public string Serie { get; set; }
        public string BusinessName { get; set; }
        public string ArrivalPoint { get; set; }
        public string Ruc { get; set; }
        public string DayIssue { get; set; }
        public string MonthIssue { get; set; }
        public string YearIssue { get; set; }
        public string TransferDate { get; set; }
        public string FagAddress { get; set; }
        public string BrandVehicle { get; set; }
        public string PlateVehicle { get; set; }
        public string RegistrationCertificate { get; set; }
        public string DriverVehicle { get; set; }
        public string DriverLicense { get; set; }
        public string TransportBusinessName { get; set; }
        public string RucTransport { get; set; }
        public string ReasonTransfer { get; set; }
        public byte? ReasonTransferSelected { get; set; }
        public int? DocEntry { get; set; }

        public virtual List<TasMaterialReferralGuideDetailCE> details { get; set; }
    }
}

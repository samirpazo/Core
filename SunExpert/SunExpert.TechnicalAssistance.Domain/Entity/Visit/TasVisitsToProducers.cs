using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasVisitsToProducers
    {
        public int VtpID { get; set; }
        public int FltID { get; set; }
        public DateTime? VtpDate { get; set; }
        public decimal? VtpEstimatedProduction { get; set; }
        public decimal? VtpCampaignStartPercentage { get; set; }
        public decimal? VtpMidCampaignPercentage { get; set; }
        public decimal? VtpEndOfCampaignPercentage { get; set; }
        public string VtpGrowthPotential { get; set; }       // VARCHAR(1000)
        public byte? VtpPriceSegmentation { get; set; }      // TINYINT
        public string VtpSegmentationReason { get; set; }    // VARCHAR(500)
        public string VtpOtherCompanies { get; set; }        // VARCHAR(500)
        public decimal? VtpSunshinePercentage { get; set; }
        public decimal? VtpPercentageAerial { get; set; }
        public decimal? VtpPercentageMarine { get; set; }
        public string VtpSunshineCommentary { get; set; }    // VARCHAR(500)
        public byte? VtpQualityFruit { get; set; }           // TINYINT
        public string VtpOtherDecisionFactor { get; set; }   // VARCHAR(500)
        public byte? VtpPriceFactor { get; set; }            // TINYINT
        public byte? VtpContractComplianceFactor { get; set; } // TINYINT
        public byte? VtpHarvestVolumeFactor { get; set; }    // TINYINT
        public int? VtpPlants { get; set; }

        public virtual List<TasNegotiationCompanies> TasNegotiationCompanies { get; set; }
        public virtual List<TasSunshineAdvantages> TasSunshineAdvantages { get; set; }
        public virtual List<TasOpportunitiesForImprovement> TasOpportunitiesForImprovement { get; set; }

        public byte? SecStatus { get; set; }     // TINYINT
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}

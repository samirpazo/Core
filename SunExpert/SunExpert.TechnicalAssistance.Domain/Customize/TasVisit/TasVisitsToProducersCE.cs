using SunExpert.TechnicalAssistance.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitsToProducersCE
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
        public string VtpSunshineCommentary { get; set; }    // VARCHAR(500)
        public byte? VtpQualityFruit { get; set; }           // TINYINT
        public string VtpOtherDecisionFactor { get; set; }   // VARCHAR(500)
        public byte? VtpPriceFactor { get; set; }            // TINYINT
        public byte? VtpContractComplianceFactor { get; set; } // TINYINT
        public byte? VtpHarvestVolumeFactor { get; set; }    // TINYINT
        public int? VtpPlants { get; set; }
        public decimal? VtpPercentageAerial { get; set; }
        public decimal? VtpPercentageMarine { get; set; }

        public byte? SecStatus { get; set; }     // TINYINT
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        //-----------------------------------------------

        public int? FagID { get; set; }
        public int? PrdID { get; set; }
        public string FltCode { get; set; } //añadido 15/11/2021 - Karen   
        public string FltName { get; set; }
        public byte? TypePrice { get; set; }
        public string FltNameOne { get; set; }
        public byte? TypeCrop { get; set; }
        public string FltCodeOrganic { get; set; } //añadido 11/11/2021 - Karen   
        public string TypeCropText { get; set; }
        public int? VrtID { get; set; }
        public string VrtIDText { get; set; }
        public string VrtDescription { get; set; }
        public byte? TypeCultive { get; set; }
        public string CultiveText { get; set; }
        public string TypeCultiveText { get; set; }
        public string FagName { get; set; }
        public string PrdCardName { get; set; }
        public decimal? FltHectares { get; set; }
        public decimal? FltVolume { get; set; }
        public string FltObservation { get; set; }
        public byte? FltLevel { get; set; }
        public int? FkFltID { get; set; }
        public string FkFltIDText { get; set; }
        public int? FltPlants { get; set; }
        public decimal? FltFlow { get; set; }
        public int? FltNLots { get; set; }
        public string FltCodSenasa { get; set; } //añadido 12/11/2021- Karen
        public string FltSowingYear { get; set; }
        public byte? FltStatus { get; set; }
        public string ZonDescription { get; set; }
        public string SzoDescription { get; set; }
        public string FagAddress { get; set; }
        public string ZonIDText { get; set; }
        public string SzoIDText { get; set; }
        public string FlpPhone { get; set; }

        public int? ZonID { get; set; }
        public int? SzoID { get; set; }

        public string TypeSupplierName { get; set; }

        public int VstCount { get; set; } //numero de visitas a un lote
        public int? GenSuperviceID { get; set; }
        //campos visitas cristhian
        public TasProducerCE Producer { get; set; }


        public int? RespCollecting { get; set; }

        //aprobación de productores
        public byte? FltApproved { get; set; }
        public string FltIDs { get; set; }
        public byte? Xstatus { get; set; }


        public string LastVisit { get; set; }
        public string FltLatituded { get; set; } //añadido 10/11/2021
        public string FltLength { get; set; } //añadido 10/11/2021
        public decimal? FltCylinder { get; set; }
        public string FltDocSenasa { get; set; }
        public decimal? FltHectaresFull { get; set; }

        public int? FltProbabilityOfSale { get; set; }
        public int? FltReasonForNoSale { get; set; }
        public decimal? FltJabasPotential { get; set; }
        public decimal? FltDistance { get; set; }

        public string FltProbabilityOfSaleText { get; set; }
        public string FltReasonForNoSaleText { get; set; }

        public virtual List<TasNegotiationCompanies> TasNegotiationCompanies { get; set; }
        public virtual List<TasSunshineAdvantages> TasSunshineAdvantages { get; set; }
        public virtual List<TasOpportunitiesForImprovement> TasOpportunitiesForImprovement { get; set; }
    }
}

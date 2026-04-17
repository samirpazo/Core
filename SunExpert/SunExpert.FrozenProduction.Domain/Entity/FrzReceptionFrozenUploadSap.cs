using Sunexpert.FreshProduction.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzReceptionFrozenUploadSap
    {
        public int RfsID { get; set; }
        public int RcfID { get; set; }
        public DateTime RfsDocumentDate { get; set; }
        public byte TypeEntryDocument { get; set; }
        public string RfsSerie { get; set; }
        public string RfsIssue { get; set; }
        public byte RfsIgv { get; set; }
        public byte TypeWeight { get; set; }
        public decimal RfsWeigth { get; set; }
        public decimal RfsWeigthGuide { get; set; }
        public decimal RfsWeightDiscart { get; set; }       
        public byte SapStatus { get; set; }
        public byte SecStatus { get; set; }   
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string RcfYulianoExt { get; set; }


        public decimal RcfWeightGuide { get; set; }
        public decimal WbbNetWeight { get; set; }
        public decimal InfRefDifference { get; set; }
        public decimal InfRefDifferencePercentage { get; set; }
        public decimal TolWeiNetGuiToleranceAcceptedCalculate { get; set; }
        public decimal DisFavKgTotalDiscartPercentage { get; set; }
        public decimal DisFavKgFavorPercentage { get; set; }
        public decimal DisFavKgFavorCalculate { get; set; }
        public decimal DisFavKgDiscartUpdateCalculate { get; set; }
        public decimal DisFavKgDiscartUpdatePercentage { get; set; }
        public decimal InfSelWeightUpdate { get; set; }
        public decimal InfSelWeightWash { get; set; }
        public decimal InfSelDiscartFavor { get; set; }
        public decimal TolWeiDisSelToleranceAcceptedCalculate { get; set; }
        public decimal TolWeiDisSelDiferenceNoAcceptedPercentage { get; set; }
        public decimal TolWeiDisSelDiferenceNoAcceptedCalculate { get; set; }
        public decimal AfavKgafavorPercentage { get; set; }
        public decimal AfavKgafavorCalculate { get; set; }
        //public decimal TolWeiDisSelDiferenceNoAcceptedPercentage { get; set; }
        //public decimal TolWeiDisSelDiferenceNoAcceptedCalculate { get; set; }
        public decimal DisTotDifferenceNoAcceptedJoinDiscartNoAccepted { get; set; }
        public decimal DisTotWeightPay { get; set; }
        public decimal RcfWeightTicket { get; set; }

        public decimal AcceptedToleranceInput { get; set; }
        public decimal AcceptedToleranceInputDiscart { get; set; }

        public decimal RfsWeigthNotSap { get; set; }
        public byte RcfWeightCondition { get; set; }

        public decimal AfavKgafavorPercentageInput { get; set; }

        public decimal RfsWeightBolillo { get; set; }

        public decimal RfsWeightDevolution { get; set; }
        public decimal RfsWeightBolilloc { get; set; }
        public string RfsObservation { get; set; }

        public decimal? RfsWeightDevolutionByPay { get; set; }
        public byte? RfsDevolutionByPay { get; set; }
        public byte ReadytoUploadSap { get; set; }
        public virtual List<FrzReceptionFrozenCaliberUploadSap> itemsCaliber { get; set; }
    }
}

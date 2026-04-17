using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzfrozenSampling
    {
        [Key]
        public int FfsID { get; set; }
        public int? RcfID { get; set; }
        public int? PseID { get; set; }
        public int? MtpID { get; set; }
        public int? LlpID { get; set; }
        public decimal FfsFatWeightMax { get; set; }
        public decimal FfsFatWeightMin { get; set; }
        public decimal FfsSamplingWeight { get; set; }
        public int? FfSsampledUnits { get; set; }
        public DateTime FfsDateSampling { get; set; }
        //public TimeSpan FfsHour { get; set; }
        public DateTime FfsHour { get; set; }
        public string FfsNumberPalletTicket { get; set; }
        public int FfsNumberJabas { get; set; } // numero de jabas 
        public byte FsfUnitMeasurement { get; set; } // unidad de muestreo 
        public int FfsDownloadNumber { get; set; } // numero de descarga
        public string FfsImage { get; set; } // imagen de muestreo 
        public string FfsObservations { get; set; } // observaciones
        public string FfsCliente { get; set; }
        public byte FfsPointSampling { get; set; }
        public int TrnID { get; set; }
        public int FfsAmountDamagedFruit { get; set; }
        public byte SecStatus { get; set; }
        public byte FfsState { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public Decimal? FfsPulpTemperature { get; set; }
        public byte? FfsIsValid { get; set; }
        public byte? TypeCleaningTruck { get; set; }
        //agregado para ver donde se hizo el muestreo//
        //public byte? FfsPlace { get; set; }
        //c//


        public virtual List<FrzBrixFrozen> DataBrixFrozen { get; set; }
        public virtual List<FrzColorFrozen> DataColorFrozen { get; set; }
        public virtual List<FrzDamageFrozen> DataDamageFrozen { get; set; }
        public virtual List<FrzFirmnessFrozen> DataFirmnessFrozen { get; set; }
        public virtual List<FrzTasteFrozen> DataTasteFrozen { get; set; }
        public virtual List<FrzPhFrozen> DataPhFrozen { get; set; }
        public virtual List<FrzMaturityFrozen> DataMaturityFrozen { get; set; }
        public virtual List<FrzSizeFrozen> DataSizeFrozen { get; set; }
        public virtual List<FrzAcidityFrozen> DataAcidityFrozen { get; set; }

        //Nuevos
        public int CumId { get; set; }
        public byte TypeTurn { get; set; }
    }
}

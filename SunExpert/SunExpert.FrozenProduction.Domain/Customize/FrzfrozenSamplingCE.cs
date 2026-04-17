using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzfrozenSamplingCE
    {
        public int FfsID { get; set; }
        public int? RcfID { get; set; }
        public int? PseID { get; set; }
        public byte? TypeShip { get; set; }
        public int? MtpID { get; set; }
        public decimal? FfsFatWeightMax { get; set; }
        public decimal? FfsFatWeightMin { get; set; }
        public decimal? FfsSamplingWeight { get; set; }
        public int? FfSsampledUnits { get; set; }
        public int? LlpID { get; set; }
        public DateTime? FfsDateSampling { get; set; }
        // public TimeSpan? FfsHour { get; set; }
        public DateTime? FfsHour { get; set; }
        public string FfsNumberPalletTicket { get; set; }
        public int? FfsNumberJabas { get; set; } // numero de jabas 
        public byte? FsfUnitMeasurement { get; set; } // unidad de muestreo 
        public int? FfsDownloadNumber { get; set; } // numero de descarga
        public string FfsImage { get; set; } // imagen de muestreo 
        public string FfsObservations { get; set; } // observaciones
        public string FfsCliente { get; set; }
        public string CardName { get; set; }
        public byte? FfsPointSampling { get; set; }
        public int? TrnID { get; set; }
        public int? FfsAmountDamagedFruit { get; set; }
        public byte? SecStatus { get; set; }
        public byte? FfsState { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public Decimal? FfsPulpTemperature { get; set; }
        public byte? FfsIsValid { get; set; }


        public string VrtName { get; set; }
        public int? VrtID { get; set; }
        public byte? MtpStatus { get; set; }

        //filtros
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCleaningTruck { get; set; }

        public virtual List<FrzBrixFrozenCE> DataBrixFrozen { get; set; }
        public virtual List<FrzColorFrozenCE> DataColorFrozen { get; set; }
        public virtual List<FrzDamageFrozenCE> DataDamageFrozen { get; set; }
        public virtual List<FrzFirmnessFrozenCE> DataFirmnessFrozen { get; set; }
        public virtual List<FrzTasteFrozenCE> DataTasteFrozen { get; set; }
        public virtual List<FrzPhFrozenCE> DataPhFrozen { get; set; }
        public virtual List<FrzMaturityFrozenCE> DataMaturityFrozen { get; set; }
        public virtual List<FrzSizeFrozenCE> DataSizeFrozen { get; set; }
        public virtual List<FrzAcidityFrozenCE> DataAcidityFrozen { get; set; }

        //Nuevos
        public int? CumId { get; set; }
        public string CumNombre { get; set; }
        public byte? TypeTurn { get; set; }

        public string DateSampling { get; set; }
        // public TimeSpan? FfsHour { get; set; }
        public string HourSampling { get; set; }

        public string ModaColor { get; set; }

        public string ProFirmnessFrozen { get; set; }

        public string DedDescription { get; set; }

        public int? LlpCorrelative { get; set; }

        public string BrixFrozen { get; set; }
        public int? SendProceess { get; set; }
        public byte? ItemStatePallet { get; set; }
    }
}

using SunExpert.General.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducer
    {
        public int AdpID { get; set; }
        public int? PrdID { get; set; }
        public int? FltID { get; set; }
        public int CmaID { get; set; }
        public int AreID { get; set; }
        public string AdpDocumentNumber { get; set; }
        public string AdpJustification { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int TypeAdvance { get; set; }
        public int? AccID { get; set; }
        public int? PrdCardCodeRc { get; set; }
        public string Observation { get; set; }
        public byte? TypeCurrency { get; set; }
        public byte? AdpStatus { get; set; }
        public string DocNumSAP { get; set; }
        public DateTime? DocDateSAP { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }
        
        public virtual List<TasAdvanceProducerDetail> AdvanceProducerDetail { get; set; }
        public virtual List<TasAdvanceProducerFarmLot> AdvanceProducerFarmLot { get; set; }


    }
}

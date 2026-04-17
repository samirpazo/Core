using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasWeeklyProjectionCE
    {
        public int? FltID { get; set; }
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
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; } //añadido 10/11/2021- Karen
        public DateTime? SecUpdate { get; set; }
        public byte? TypeWeeklyProjection { get; set; } //añadido 19/01/2026 - Alvaro
        public string ZonDescription { get; set; }
        public string SzoDescription { get; set; }
        public string FagAddress { get; set; }
        public string ZonIDText { get; set; }
        public string SzoIDText { get; set; }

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

        public int WptID { get; set; }
        public int? CmaID { get; set; }
        public string CmaName { get; set; }
        public int PrsSuperviceID { get; set; }
        public string SuperviceName { get; set; }
        public int PdsID { get; set; }
        public int WptYear { get; set; }
        public int WptProjectedJabas { get; set; }
        public DateTime? WptDateBegin { get; set; }
        public DateTime? WptDateEnd { get; set; }
        public int HvsRealJabas { get; set; }
        public int WeekNumber { get; set; }
        public string Color { get; set; }
        public string PdsName { get; set; }
        public DateTime? PdsDateBegin { get; set; }
        public DateTime? PdsDateEnd { get; set; }
    }
}

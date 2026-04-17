using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAgriculturalFarmCE
    {
        public int? FagID { get; set; }
        public int? PrdID { get; set; }
        public int PrsID { get; set; }  // FK DE PERSONA
        public DateTime? FrcDateBegin { get; set; }  // FECHA QUE INICIÓ COMO RESPONSABLE DE COBRAR
        public DateTime? FrcDateEnd { get; set; }  // FECHA QUE SE LE DIO DE BAJA COMO RESPONSABLE DE COBRAR
        public byte? FrcStatus { get; set; }
        public string PrdCardName { get; set; }
        public string FagCode { get; set; }
        public string FagCodeOrganic { get; set; }
        public string FltCodSenasa { get; set; }
        public string FagName { get; set; }
        public int RespCollecting { get; set; }
        public int RespSupervisor { get; set; }
        public string FagAddress { get; set; }
        public string FagPlotReference { get; set; }
        public byte? TypeCondition { get; set; }
        public string TypeConditionText { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropText { get; set; }
        public int? ZonID { get; set; }
        public string ZonIDText { get; set; }
        public int? SzoID { get; set; }
        public string SzoIDText { get; set; }
        public decimal? FagHectares { get; set; }
        public byte? FagStatus { get; set; }
        public string FagLatitude { get; set; }
        public string FagLength { get; set; }
        public int? StrID { get; set; }
        public string StrIDText { get; set; }
        public int? SstrID { get; set; }
        public string SstrIDText { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? IsPrimary { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveText { get; set; }
        public int? PrdStatusSap { get; set; }
        public string PrdText { get; set; }
        public string DefZonText { get; set; }
        public string DefSzoText { get; set; }
        public int FltID { get; set; }
        public string FltName { get; set; }
        public int VrtID { get; set; }
        public string VrtDescription { get; set; }
        public int VstCount { get; set; } //umero de visitas a un lote

        public int? GenSuperviceID { get; set; }



        public string FltCode { get; set; } //añadido 15/11/2021 - Karen   
        public byte? TypePrice { get; set; }
        public string FltNameOne { get; set; }
        public string FltCodeOrganic { get; set; } //añadido 11/11/2021 - Karen   
        public string VrtIDText { get; set; }
        public string CultiveText { get; set; }
        public decimal? FltHectares { get; set; }
        public decimal? FltVolume { get; set; }
        public string FltObservation { get; set; }
        public byte? FltLevel { get; set; }
        public int? FkFltID { get; set; }
        public string FkFltIDText { get; set; }
        public int? FltPlants { get; set; }
        public decimal? FltFlow { get; set; }
        public int? FltNLots { get; set; }
        public string FltSowingYear { get; set; }
        public byte? FltStatus { get; set; }
        public string ZonDescription { get; set; }
        public string SzoDescription { get; set; }
        public string FlpPhone { get; set; }

        public string TypeSupplierName { get; set; }

        //campos visitas cristhian
        public TasProducerCE Producer { get; set; }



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
        public string SupervisorName { get; set; }
        public string FltReasonForNoSaleText { get; set; }       
        public byte? TypePartner { get; set; }
        public string TypePartnerName { get; set; }

    }
}
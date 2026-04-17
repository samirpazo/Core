using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentCE
    {
        public int ID { get; set; }
        public int? TrcID { get; set; }
        public int? RcfID { get; set; }
        public string TrcMounth { get; set; }
        public int? TrcWeek { get; set; }
        public DateTime TrcDateReception { get; set; }
        public byte? TypeCoste { get; set; }
        public string TypeCosteName { get; set; }
        public string TrcPlate { get; set; }
        public string TrcTypeVehicleName { get; set; }
        public string TrcReasonSocial { get; set; }
        public string TrcRuc { get; set; }
        public int? ZonID { get; set; }
        public string ZonName { get; set; }
        public string FltName { get; set; }
        public string FagNameAddress { get; set; }
        public string PrdName { get; set; }
        public string TrcNumberHarvestGuide { get; set; }

        public string TrcNumberReferralGuide { get; set; }
        public string TrcNumberFerralGuideDriver { get; set; }
        public string TrcGngNumberGuideMaterials { get; set; }
        public string TrcGngNumberGuideRemitente { get; set; }
        public string TypeCropName { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? TypeModel { get; set; }
        public string TypeModelName { get; set; }
        public int? TrcRange { get; set; }

        public int? TrcJabasHarvested { get; set; }

        public byte? TypeCharge { get; set; }
        public string TypeChargeName { get; set; }
        public int? TrcDistance { get; set; }
        public int? TrcCapacityMin { get; set; }
        public int? TrcCapacityMax { get; set; }
        public int? TrcJabasHarvestedAditional { get; set; }


        //Centro de Costo
        public int? BslID { get; set; }
        public string BslName { get; set; }
        public string CceID { get; set; }
        public string CceName { get; set; }
        public string CsaAccount { get; set; }
        public string CsaAccountName { get; set; }
        public string CsaAccountConcept { get; set; }
        public string CsaDescription { get; set; }



        public byte? TypeCultive { get; set; }
        public int Indicador { get; set; }
        public int PymHigherDistance { get; set; }


        public string OrdAttach1 { get; set; }
        public string OrdAttach2 { get; set; }
        public string OrdAttach3 { get; set; }
        public string OrdAttach4 { get; set; }


        public int ZonkM { get; set; }
        public byte TypeZonLocation { get; set; }
        public string TypeZonLocationName { get; set; }


        //public int cCodeID { get; set; }
        //public string cMounth { get; set; } //Mes
        //public int cWeek { get; set; } //Semana
        //public DateTime cDateHarvest { get; set; } //Fecha Cosecha
        //public string  cZon1 { get; set; } //Zona 1
        //public string cCoste { get; set; } //Costo = Jabas, Materiales
        //public int cCapacity { get; set; } //Capacidad Vehiculo
        //public string cPlate { get; set; } //Placa Vehiculo
        //public string cSocialReason { get; set; } //Razon Social
        //public string cRuc { get; set; }
        //public string cNumerCodeSenasa { get; set; } //Codigo Senasa
        //public string cZonName { get; set; } //Nombre Zona
        //public string cAdreesFund { get; set; } //Direccion Fundo
        //public string cProducerNameFund { get; set; } // Nombre Producto de Fundo
        //public string  cRemisionGuide { get; set; } //Guia Remision
        //public string CarrierReferralGuide { get; set; } //Guia Remision de Transportista
        //public int JabasTruckCapacity { get; set; }  //Capacidad Jabas Camion
        //public int JabasAditional { get; set; } //Jabas adicionales
        //public int TotalHarvestedJabas { get; set; } //Total Jabas Cosechadas
        //public string  cRouteKM { get; set; } //Ruta KM
        //public string cCultiveID { get; set; }
        //public string cZonID { get; set; }

        //public int cWIWithoutIGV { get; set; } //Sin IGV
        //public string cNumberInvoice { get; set; } //Numero Factura
        //public string cTLap { get; set; } //Vueltas
    }
}

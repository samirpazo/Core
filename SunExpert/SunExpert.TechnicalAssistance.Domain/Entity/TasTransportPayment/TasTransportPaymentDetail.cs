using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentDetail
    {
        public int? TrcID { get; set; }
        public int PymID { get; set; }
        public int RcfID { get; set; }
        public string TrcMounth { get; set; }
        public int? TrcWeek { get; set; }
        public DateTime TrcDateReception { get; set; }
        public byte? TypeCoste { get; set; }
        //public string TypeCosteName { get; set; }
        public string TrcPlate { get; set; }
        //public string TrcReasonSocial { get; set; }
        //public string TrcRuc { get; set; }
        public int ZonID { get; set; }
        //public string ZonName { get; set; }
        //public string FltName { get; set; }
        //public string FagNameAddress { get; set; }
        //public string PrdName { get; set; }
        public string TrcNumberHarvestGuide { get; set; }
        public string TrcNumberReferralGuide { get; set; }
        public int? TrcJabasHarvested { get; set; }
        public int? TrcJabasHarvestedAditional { get; set; }
        public int? TrcRange { get; set; }

        public byte? TypeCharge { get; set; }
        //public string TypeChargeName { get; set; }


        //Centro de Costo
        public int? BslID { get; set; }
        //public string BslName { get; set; }
        public string CceID { get; set; }
        //public string CceName { get; set; }
        public string CsaAccount { get; set; }
        //public string CsaAccountName { get; set; }
        //public string CsaAccountConcept { get; set; }
        //public string CsaDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }




        public decimal OddTaxAmount { get; set; }
        public decimal OddUnitPrice { get; set; }
        public decimal OddAmount { get; set; }









        public virtual TasTransportPayment TasTransportPayment { get; set; }

        //public int cPaymentID { get; set; }
        //public string cMounth { get; set; } //Mes
        //public int cWeek { get; set; } //Semana
        //public DateTime cDateHarvest { get; set; } //Fecha Cosecha
        //public string cZon1 { get; set; } //Zona 1
        //public int cCosteID { get; set; } //Costo = Jabas, Materiales
        //public int cCapacity { get; set; } //Capacidad Vehiculo
        //public string cPlate { get; set; } //Placa Vehiculo
        //public string cSocialReason { get; set; } //Razon Social
        //public string cRuc { get; set; }
        //public string cNumerCodeSenasa { get; set; } //Codigo Senasa
        //public string cZonName { get; set; } //Nombre Zona
        //public string cAdreesFund { get; set; } //Direccion Fundo
        //public string cProducerNameFund { get; set; } // Nombre Producto de Fundo
        //public string cRemisionGuide { get; set; } //Guia Remision
        //public string CarrierReferralGuide { get; set; } //Guia Remision de Transportista
        //public int JabasTruckCapacity { get; set; }  //Capacidad Jabas Camion
        //public int JabasAditional { get; set; } //Jabas adicionales
        //public int TotalHarvestedJabas { get; set; } //Total Jabas Cosechadas
        //public string cRouteKM { get; set; } //Ruta KM
        //public float cWIWithoutIGV { get; set; } //Sin IGV
        //public string cNumberInvoice { get; set; } //Numero Factura
        //public string cTLap { get; set; } //Vueltas
        //public float cCostPerTrip { get; set; } //Costo por viaje
        //public float cAdditionalCost { get; set; } //Costo adicional
        //public float cTotalCharged { get; set; } //Total Facturado

        ////Costo Estimado
        //public float cCostPerBag { get; set; } //Costo por Jaba Estimado
        //public float cCostPerKilo { get; set; } //Costo por Kilo
        //public float cCostPerKiloDolar { get; set; } //Costo por Kilo Dolares Estimado

        ////Costo Real
        //public float cKgReceived { get; set; } //KG Recepcionados
        //public float AverageKg { get; set; } //KG Promedio
        //public float cCostPerKiloReal { get; set; } //Costo por Kilo Real
        //public float cCostPerKiloDolarReal { get; set; } //Costo por Kilo Dolares Real

        //public DateTime cDateInvoice { get; set; } //Fecha Factua
        //public DateTime cDatePayment { get; set; } //Fecha Pago
        //public string cCultiveID { get; set; }
        //public string cZonID { get; set; }
        //public int UsrCreateID { get; set; }
        ////public byte SecStatus { get; set; }


        ////Linea de Negocio
        //public int cBusinessLineID { get; set; }
        //public string cCostCenterID { get; set; }
        //public string cCodeAccountID { get; set; }


        public byte TypeCultive { get; set; }
        public byte TypeModel { get; set; }


    }
}

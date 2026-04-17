using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentCalculateCE
    {



        public int PymID { get; set; }
        public string PymMounth { get; set; }
        public int? PymWeek { get; set; }
        public string PymPlate { get; set; }
        public int? PymJabasHarvested { get; set; }
        public int? PymJabasHarvestedDifference { get; set; }
        public int? PymJabasHarvestedTotal { get; set; }
        public decimal? PymPrice { get; set; }
        public decimal? PymPriceAditional { get; set; }
        public decimal? PymPriceTotal { get; set; }
        public byte PymStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }


        public decimal? OrdSubTotal { get; set; }
        public decimal? OrdTaxAmount { get; set; }
        public decimal? OrdTotal { get; set; }


        public int? OrdID { get; set; }
        public string OrdDocumentNumber { get; set; }
        public int? ConID { get; set; }
        public byte? TypeCurrency { get; set; }
        public int? CmpID { get; set; }
        public string QuoteNumber { get; set; }
        public int? ClassOperationPurchase { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public DateTime? OrdDate { get; set; }
        public string OrdAttach1 { get; set; }
        public string OrdAttach2 { get; set; }
        public string OrdAttach3 { get; set; }
        public string OrdAttach4 { get; set; }


        //public int cPaymentID { get; set; }
        //public string cMounth { get; set; } //Mes
        //public int cWeek { get; set; } //Semana
        //public DateTime cDateHarvest { get; set; } //Fecha Cosecha
        //public string cZon1 { get; set; } //Zona 1
        //public string cCosteName { get; set; } //Costo = Jabas, Materiales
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
        //public double cWIWithoutIGV { get; set; } //Sin IGV
        //public string cNumberInvoice { get; set; } //Numero Factura
        //public string cTLap { get; set; } //Vueltas
        //public double cCostPerTrip { get; set; } //Costo por viaje
        //public double cAdditionalCost { get; set; } //Costo adicional
        //public double cTotalCharged { get; set; } //Total Facturado

        //////Costo Estimado
        //public double cCostPerBag { get; set; } //Costo por Jaba Estimado
        //public double cCostPerKilo { get; set; } //Costo por Kilo
        ////[Range(0, 9999999999999999.9999)]
        //public double cCostPerKiloDolar { get; set; } //Costo por Kilo Dolares Estimado

        //////Costo Real
        //public double cKgReceived { get; set; } //KG Recepcionados
        //public double AverageKg { get; set; } //KG Promedio
        //public double cCostPerKiloReal { get; set; } //Costo por Kilo Real
        //public double cCostPerKiloDolarReal { get; set; } //Costo por Kilo Dolares Real

        //public DateTime cDateInvoice { get; set; } //Fecha Factua
        //public DateTime cDatePayment { get; set; } //Fecha Pago
        //public int UsrCreateID { get; set; }
        //public byte SecStatus { get; set; }

        ////Linea de Negocio
        //public int cBusinessLineID { get; set; }
        //public string cCostCenterID { get; set; }
        //public string cCodeAccountID { get; set; }



    }
}

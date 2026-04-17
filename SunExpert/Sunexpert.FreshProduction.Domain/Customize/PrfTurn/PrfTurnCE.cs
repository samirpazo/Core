using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;


namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnCE
    {

        public int TrnID { get; set; }
        public byte? TypeShip { get; set; }
        public byte? TypeArea { get; set; }
        public byte? TypeAre { get; set; }
        public string TypeAreName { get; set; }
        public byte? TypeTurn { get; set; }
        public string TypeTurnName { get; set; }
        public byte? TrnStatus { get; set; }
        public byte? SecStatus { get; set; }

        public DateTime TnrDateBegin { get; set; }
        public DateTime? TnrDateEnd { get; set; }

        public PrfTurnStopCE PrfTurnStopCE { get; set; }
        public PrfTurnPresentationCE PrfTurnPresentationCE { get; set; }


        //REPORTE PRODUCTIVIDAD 
        //RECEPCION FRESCOS
        public decimal? QuantityWorker { get; set; }
        public decimal? QuantityxHR { get; set; }
        public decimal? ExpectationxHR { get; set; }
        public decimal? BoxesxHR { get; set; }
        public decimal? BRIX { get; set; }
        public int? NumberNoReceptions { get; set; }
        public int? NumberBoxesNoReceptions { get; set; }

        public decimal? PUtilization { get; set; }
        public decimal? PEfficiency { get; set; }
        public decimal? pProductivity { get; set; }
        public decimal? HoursWorked { get; set; }
        public decimal? Hours { get; set; }


        public List<PrfReceptionFreshCE> Varieties { get; set; }
        public List<PrfReceptionFreshCE> Zones { get; set; }
        public List<PrfTurnReceptionFreshTruckCE> PrfTurnReceptionFreshTruckCE { get; set; }
        public List<PrfTurnReceptionFreshUnloadStopCE> PrfTurnReceptionFreshUnloadStopCE { get; set; }


        public List<PrfTurnCalibratedSupplyCE> PrfTurnCalibratedSupplyCE { get; set; }
        public List<PrfTurnCalibratedSupplyCaliberCE> PrfTurnCalibratedSupplyCaliberCE { get; set; }
        public List<PrfTurnCalibratedSupplyAllCE> PrfTurnCalibratedSupplyAllCE { get; set; }


        public List<PrfTurnWorkerTransferCE> PrfTurnWorkerTransferCE { get; set; }







        //DATOS EXTRAS SOBRE DAÑOS
        public decimal QUEREZA { get; set; }
        public decimal TRIPS { get; set; }
        public decimal OIDIUM { get; set; }
        public decimal MINADOR { get; set; }
        public decimal PUNTO_NEGRO { get; set; }
        public decimal LENTICELA { get; set; }
        public decimal INSOLACION { get; set; }
        public decimal MANCHA_MARRON { get; set; }
        public decimal RAJADO { get; set; }
        public decimal PORO { get; set; }
        public decimal GOLPE { get; set; }
        public decimal GOLPE_POR_JABA { get; set; }
        public decimal UÑAS { get; set; }
        public decimal LATEX { get; set; }
        public decimal COSTRAS { get; set; }
        public decimal M_PERIDOICO { get; set; }
        public decimal LASTIMADO { get; set; }
        public decimal MATERIA_SECA { get; set; }

        public byte? xFlag { get; set; }
        public int? TOTAL_DA_INTENSIDAD { get; set; }
        public string TOLDO { get; set; }
        public string LIMPIEZA { get; set; }
        public string VISTO_BUENO { get; set; }
        public int? UNIDADES { get; set; }
        public decimal? TOTAL_DAÑO { get; set; }
        public decimal? PORCEN_PRIMERA { get; set; }
        public decimal? PORCEN_SEGUNDA { get; set; }
        public string PRECINTO_LLEGADA { get; set; }
        public decimal? TOTAL_DA_INTENSIDAD_ALL { get; set; }





        public List<PrfTurnPackingEurHeaderCE> PrfTurnPackingEurHeaderCE { get; set; }
        public List<PrfTurnPackingEurStopCE> PrfTurnPackingEurStopCE { get; set; }
        public List<PrfTurnPackingEurWorkerCE> PrfTurnPackingEurWorkerCE { get; set; }
        public List<PrfTurnPackingEurSupplyingCE> PrfTurnPackingEurSupplyingCE { get; set; }

        public List<PrfTurnPackingEurKGCE> PrfTurnPackingEurKGCE { get; set; }



        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        // public int? TrnID { get; set; }
        // public string TrnDescription { get; set; }
        // public byte? TypeArea { get; set; }
        //// public int TrnID { get; set; }
        // public DateTime? TnrDateBegin { get; set; }
        // public DateTime? TrnDateEnd { get; set; }
        public string TnrObservation { get; set; }
        //// public string TrnDescription { get; set; }
        // public byte? DedValue { get; set; }
        // public byte? TrnStatus { get; set; }
        // public byte? SecStatus { get; set; }
        // public string DedDescription { get; set; }
        // //public byte TypeArea { get; set; }
        // public int? DedID { get; set; }
        // public byte? Buttom { get; set; }
        // public int? UsrUpdateID { get; set; }
        // public int? UsrCreateID { get; set; }
        // public DateTime? SecCreate { get; set; }
        // public DateTime? SecUpdate { get; set; }

        public byte? TypeCultive { get; set; }

    }
}

using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnLinesProcessCE
    {
        public int? ClpID { get; set; }
        public byte? TypeCultive { get; set; }
        public int? LncID { get; set; }
        public int? PdcID { get; set; }
        public int? CecID { get; set; } //
        public int? ClpState { get; set; }
        public int? NtpID { get; set; }

        //Agregados c
        // public byte TypePresentation { get; set; } //
        public byte? TypeCut { get; set; } //
        public string TypeCutName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCrop { get; set; } //
        public byte? TypeSolution { get; set; } //
        public int? CumID { get; set; } //
        public string CumNombre { get; set; }
        public string PchDateStart1 { get; set; }
        public string PchDateEnd1 { get; set; }
        public DateTime? PchDateStart { get; set; }
        public byte? PchState { get; set; } //
        public int? PchID { get; set; }
        public DateTime? PchDateEnd { get; set; }
        public int? DtbID { get; set; }
        //fin

        public int? CountDetail { get; set; }
        public int? categoriaID { get; set; }
        public string LncDescription { get; set; }//nombre de linea
        public string CecDescription { get; set; } //nombre de la salida de categoria
        public string CecColor { get; set; } // color de la salida de categoria
        public int? CttID { get; set; }
        public string CttName { get; set; }
        public byte? CttPosition { get; set; }
        public string PdcDescription { get; set; }
        public string PdgNameGroup { get; set; }
        public int? PdgID { get; set; }
        public int? numberPerson { get; set; }
        public string PgdName { get; set; }
        public string PgdLastName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpDatePersons { get; set; }
        public DateTime LpmHourInitial { get; set; }


        public int? CotID { get; set; }
        public string CotObservation { get; set; }
        public string CotObservationHourN { get; set; }



        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }// verificar el ?
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


        public List<int> List { get; set; }
        public int? PgdID { get; set; }
        public DateTime? DateProcess { get; set; }
        public int? TypeTurn { get; set; }


        public byte? ClpStartTurn { get; set; }
        public DateTime? ClpInitialDate { get; set; }
        public DateTime? ClpFinalizedDate { get; set; }
        public int? TrnID { get; set; }

        // TRANFER PERSON
        public int? PdgIDOrigin { get; set; }
        public int PdgIDDestiny { get; set; }
        public byte? DlpState { get; set; }


        public virtual List<FrzCtnLinesProcessResponsibleDetail> FrzCtnLinesProcessResponsibleDetail { get; set; }

        public DateTime LpmHourTransferPerson { get; set; }
        public int? PchPeriodo { get; set; }
        public string TraceabilityID { get; set; }
        public int? LpcQuantityJaba { get; set; }
        public string TypePeriodoName { get; set; }
        public byte? TypeAccordance { get; set; }
        public string ReasonNonConformity { get; set; }
        public string TypeAccordanceName { get; set; }
        public decimal? SAverageWeightJabaN { get; set; }
        public decimal? PesoEnviado { get; set; }
        public decimal? PesoRecibido { get; set; }
        public decimal? PesoFin { get; set; }
        public decimal? MOD { get; set; }
        public decimal? MOI { get; set; }
        public int? TypeFreezing { get; set; }
        public decimal? TotalDefectsWeight { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? PcsPpa { get; set; }
        public decimal? PcsPpb { get; set; }
        public decimal? PcsPpTotal { get; set; }


    }
}

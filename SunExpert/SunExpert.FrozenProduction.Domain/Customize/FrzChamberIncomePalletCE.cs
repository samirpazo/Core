using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberIncomePalletCE
    {
        public int? CipID { get; set; }
        public int? PtnID { get; set; }
        public int? PapID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCut { get; set; }
        public byte? TypeTurn { get; set; }
        public byte? TypePresentation { get; set; }
        public string CustomerCardCode { get; set; }
        public string CustomerCardName { get; set; }
        public DateTime? CipDateBegin { get; set; }
        public DateTime? CipDateEnd { get; set; }
        public byte? CipStatus { get; set; }
        public int? CipExit { get; set; }

        public int? CdlID { get; set; }
        public int? NumberSide { get; set; }
        public int? NumberColumn { get; set; }
        public int? Lane { get; set; }

        public byte? CdlLevel { get; set; }
        public string CdlDscription { get; set; }


        // LISTAR CAMARAS DE DESPACHO
        public int? CdtID { get; set; }
        public string CdtDescripcion { get; set; }
        //


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        //para el ingreso
        public int? CdtNumberColumn { get; set; }
        public int? CdtLane { get; set; }
        public int? CdtNumberSides { get; set; }

        // paginado
        public string TypeCultiveName { get; set; }
        public string TypeCutName { get; set; }
        public string TypeTurnName { get; set; }
        public string TypePresentationName { get; set; }

        public int? PalletGroupID { get; set; }
        public int? CdtWarehouses { get; set; }
        public string PalletLocation { get; set; }

        public string DateIncome { get; set; }
        public int? NPalletGroup { get; set; }
        public string TraceabilityID { get; set; }
        public string CumNombre { get; set; }
        public int? CumID { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public int? NumberBoxes { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public int? PositionsLeve { get; set; }
        public int? SideID { get; set; }
        public int? NumberLanes { get; set; }
        public int? NumberLevels { get; set; }
        public List<FrzChamberIncomePalletDetailCE> palletDetailCEs { get; set; }
        public int? IsObserved { get; set; }
        public string PalletGroupIDS { get; set; }
        public List<FrzChamberIncomePalletCE> PalletsGroups { get; set; }
        public List<FrzChamberIncomePalletCE> PalletsGroupsIn { get; set; }
        public string TypePackingName { get; set; }
        public List<FrzChamberIncomePalletCE> PalletsGroupsIDpacking { get; set; }
        public int? CidID { get; set; }
        public int? TypeEntry { get; set; }
        public string TypeEntryName { get; set; }
        public int? TypePacking { get; set; }
        public int? CbdID { get; set; }
        public string BransName { get; set; }
        public string TraceabilityIDs { get; set; }
        public string RcfIDs { get; set; }
        public string IsObservedString { get; set; }
        public string CbdBrans { get; set; }
        public string CecDescription { get; set; }
        public string Observation { get; set; }
        public int? numberShipment { get; set; } //numero de correlativo para el prepacking
        public int? Lote { get; set; }
        public string TypeVariantString { get; set; }
        public string TypeProductiontString { get; set; }
        public string StateFinalString { get; set; }
        public int? CmaID { get; set; }
        public int? ChgID { get; set; }
        public int? CppID { get; set; }
    }
}

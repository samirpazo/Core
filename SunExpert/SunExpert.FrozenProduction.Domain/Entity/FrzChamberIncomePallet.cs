using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberIncomePallet
    {
        public int CipID { get; set; }
        public int CdtID { get; set; }
        //public int PapID { get; set; }


        public int CipExit { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        //public byte TypeCut { get; set; }
        //public byte TypeTurn { get; set; }
        //public byte TypePresentation { get; set; }
        /* public string CustomerCardCode { get; set; }
        public string CustomerCardName { get; set; }
        public DateTime CipDateBegin { get; set; }
        public DateTime CipDateEnd { get; set; }
        public byte CipStatus { get; set; }*/

        public int NumberSide { get; set; }
        public int NumberColumn { get; set; }
        public int Lane { get; set; }
        public int CdlID { get; set; }
        //      
        public int CumID { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        /* public int UsrUpdateID { get; set; }*/
        public int UsrUpdateID { get; set; }

        public int PalletGroupID { get; set; }

        public int SideID { get; set; }
        public int NumberLanes { get; set; }
        public int NumberLevels { get; set; }
        public int NumberBoxes { get; set; }
        public decimal WeightNetBoxes { get; set; }
        public int PositionsLeve { get; set; }
        public string PalletLocation { get; set; }
        public string PalletGroupIDS { get; set; }
        public int TypeEntry { get; set; }
        public int CbdID { get; set; }
        public int TypePacking { get; set; }
        public int TypeCut { get; set; }
        public string TraceabilityID { get; set; }
        public string Observation { get; set; }
        public int NewPalletGroup { get; set; }
        public int StateFinal { get; set; }
        public int Lote { get; set; }
        public int CmaID { get; set; }
        public virtual List<FrzChamberIncomePalletDetail> IncomePalletDetail { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberDispatchTunnelsCE
    {
        [Key]
        public int CdtID { get; set; }
        public string CdtDescripcion { get; set; }
        public int? CdtStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrID { get; set; }
        public int? UsrUpdate { get; set; }
        public int? CdtCapacity { get; set; }
        public int? CdtCapacityTon { get; set; }
        public int? inCarUsage { get; set; }
        public int? CdtNumberColumn { get; set; }
        public int? CdtNumberSides { get; set; }
        public int? CdtLane { get; set; }
        public byte? MaxLevel { get; set; }
        public List<FrzChamberIncomePalletCE> Pallets { get; set; }

        public List<FrzchamberdispatchtunnelsLevelCE> Levels { get; set; }

        //FILTER
        public int? CdlID { get; set; }
        public int? UsrCreateID { get; set; }
        public int? CdlLevel { get; set; }
        public int? NumberSide { get; set; }
        public int? NumberColumn { get; set; }
        public int? Lane { get; set; }
        public int? CipID { get; set; }
        public int? CdtWarehouses { get; set; }
        public string CdtWareHousesName { get; set; }
        public int? NumberLanes { get; set; }
        public int? NumberLevels { get; set; }
        public int? PositionsLeve { get; set; }
        public int? SideID { get; set; }
        public string PalletLocation { get; set; }

        public string DateIncome { get; set; }
        public int? NPalletGroup { get; set; }
        public string TraceabilityID { get; set; }
        public string CumNombre { get; set; }
        public string VrtDescription { get; set; }
        public int? NumberBoxes { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public string BransName { get; set; }
        public string TypeCutName { get; set; }
        public string TypePresentationName { get; set; }
        public string HourIncome { get; set; }
        public string CbdBrans { get; set; }
        public string Observation { get; set; }
        public int? Lote { get; set; }
    }
}

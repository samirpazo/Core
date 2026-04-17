using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberDispatchTunnelsDetailsCE
    {
        public int CddID { get; set; }
        public int CdtID { get; set; }

        public int SideID { get; set; }
        public int NumberLanes { get; set; }
        public int NumberLevels { get; set; }
        public int PositionsLevel { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public string SideDescription { get; set; }
        public int NumberStart { get; set; }
        public FrzChamberDispatchTunnelsChamberCE chamber { get; set; }


        public string TypeSideName { get; set; }
        public int? CdtNumberSides { get; set; }
        public string PalletLocation { get; set; }
        public int? PositionsLeve { get; set; }


    }
}

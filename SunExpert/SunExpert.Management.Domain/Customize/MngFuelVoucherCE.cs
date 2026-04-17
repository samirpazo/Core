using System;

namespace SunExpert.Management.Domain
{
    public partial class MngFuelVoucherCE
    {
        public int FlvID { get; set; }
        public DateTime FlvDate { get; set; }
        public DateTime FlvDateEnd { get; set; }
        public string FlvDocumentNumber { get; set; }
        public int VehID { get; set; }
        public string VehPlate { get; set; }
        public decimal FlvQuantity { get; set; }
        public byte TypeFuel { get; set; }
        public string TypeFuelText { get; set; }
        public decimal FlvPrice { get; set; }
        public byte FlvStatus { get; set; }
        public string FlvStatusText { get; set; }
        public byte SecStatus { get; set; }

    }
}

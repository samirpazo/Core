using System;

namespace SunExpert.Management.Domain
{
    public partial class MngFuelVoucher
    {
        public int FlvID { get; set; }
        public DateTime FlvDate { get; set; }
        public string FlvDocumentNumber { get; set; }
        public int VehID { get; set; }
        public decimal FlvQuantity { get; set; }
        public byte TypeFuel { get; set; }
        public decimal FlvPrice { get; set; }
        public byte FlvStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}

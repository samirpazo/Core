using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Domain.Entity
{
    public class SleSalesOrders
    {
        public int SosID { get; set; }
        public int CsoID { get; set; }

        public string SosUnitOfMeasuarement { get; set; }
        public string SosUserUnitOfMeasuarement { get; set; }
        public string SosArtCode { get; set; }
        public string SosArtName { get; set; }
        public string SosCurrency { get; set; }
        public Decimal? SosUnitPrice { get; set; }
        public string SosTaxCode { get; set; }
        public Decimal? SosTax { get; set; }
        public Decimal? SosTaxAmount { get; set; }
        public Decimal? SosSubtotal { get; set; }
        public Decimal? SosTotal { get; set; }
        public string SosAdditionalDescription { get; set; }
        public int SosAmount { get; set; }
        public DateTime? SosEstimatedDeliveryDay { get; set; }
        public DateTime? SosDeliveryDate { get; set; }
        public DateTime? SosRegistrationDate { get; set; }
        public int TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int TypeCaliber { get; set; }

        public byte? SosStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleSalesOrdersCE
    {
        public int SosID { get; set; }
        public int CsoID { get; set; }

        public string SosUnitOfMeasuarement { get; set; }
        public string SosUserUnitOfMeasuarement { get; set; }
        public string SosArtCode { get; set; }
        public string SosArtName { get; set; }
        public int SosCurrency { get; set; }
        public string SosCurrencyName { get; set; }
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
        public string TypeCultiveName { get; set; }
        public int VrtID { get; set; }
        public string VrtIDName { get; set; }
        public int TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }

        public byte? SosStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}

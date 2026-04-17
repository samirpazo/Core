using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasPaymentCategoryCE
    {
        public int CtgID { get; set; } //?
        public string CtgDescription { get; set; }
        public byte? TypePaymentCategory { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - CATEGORIA DE PAGOS
        public string PaymentCategoryText { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - NOMBRE DE CAT PAGOS
        public byte? TypeDiscardCategory { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - CATEGORIA DE PAGOS
        public string TypeDiscardCategoryText { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - NOMBRE DE CAT PAGOS
        public byte? TypeCultive { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - CULTIVO
        public string CultiveText { get; set; } // CAMPOS NUEVO AGREGADOS - KAREN 25/11/2021 - NOMBRE DEL CULTIVO
        public string Estado { get; set; }
        public string TypeShipName { get; set; }
        public byte? CtgStatus { get; set; }
        public byte? TypeShip { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeLineBusinessText { get; set; }
    }
}

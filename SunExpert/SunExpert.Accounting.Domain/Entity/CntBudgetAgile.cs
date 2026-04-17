using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Accounting.Domain.Entity
{
    public class CntBudgetAgile
    {
        public int BgtID { get; set; }
        public string BgtCondition { get; set; }
        public int BgtCodeCC { get; set; }
        public string BgtCostCenter { get; set; } // Cambiado de int a string
        public int BgtAccountCode { get; set; } // Cambiado de string a int
        public string BgtDenomination { get; set; }
        public string BgtAccountGroup { get; set; }
        public long BgtAccountCeco { get; set; } // Cambiado de int? a long (bigint)
        public string BgtManagerSent { get; set; }
        public string BgtResponsibleSent { get; set; }
        public string BgtManagerResponsible { get; set; }
        public string BgtResponsible { get; set; }
        public string BgtUserManagement { get; set; }
        public string BgtArea { get; set; }
        public int BgtCode2D { get; set; } // Cambiado de string a int
        public string BgtExpenseType { get; set; }
        public int BgtBusinessLineCode { get; set; } // Cambiado de string a int
        public string BgtBusinessLine { get; set; }
        public string BgtCostTypeCode { get; set; }
        public decimal? BgtCostTypeCode2 { get; set; } // Cambiado de string a decimal?
        public string BgtMaterialServiceCode { get; set; }
        public string BgtMaterialServiceDescription { get; set; }
        public string BgtGloss { get; set; }
        public int BgtYear { get; set; } // Cambiado de string a int
        public string BgtMonth { get; set; }
        public decimal? BgtQuantity { get; set; } // Cambiado de int? a decimal?
        public string BgtUnitMeasure { get; set; }
        public decimal? BgtUnitPrice { get; set; }
        public string BgtOriginCurrency { get; set; }
        public decimal? BgtTotalOriginCurrency { get; set; }
        public decimal? BgtExchangeRate { get; set; }
        public decimal BgtTotalUSD { get; set; } // Cambiado de decimal? a decimal (NOT NULL en DB)
        public decimal BgtTotalPEN { get; set; } // Cambiado de decimal? a decimal (NOT NULL en DB)
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
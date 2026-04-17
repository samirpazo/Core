using System;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleStatementRegisterCE
    {
        public int SttID { get; set; }
        public int? StrID { get; set; }

        // SAP
        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public DateTime? DocDate { get; set; }
        public string ShipToCode { get; set; }
        public string Address { get; set; }

        public string U_SYP_BOOKING { get; set; }
        public string U_SYP_MDND { get; set; }

        public DateTime? U_SYP_ETD { get; set; }
        public DateTime? U_SYP_ETA { get; set; }
        public DateTime? U_SYP_MDFE { get; set; }
        public DateTime? U_SUN_RTA { get; set; }

        public string U_SYP_CONTENEDOR { get; set; }
        public string U_SYP_NAVE { get; set; }
        public string U_SYP_VIAJE { get; set; }
        public DateTime? U_SYP_FGUIA { get; set; }

        public string U_SYP_TEMPBL { get; set; }
        public string U_SYP_VARIEDAD { get; set; }
        public string U_SYP_TIPCAJ { get; set; }

        public decimal? U_SYP_TCAJAS { get; set; }
        public decimal? U_SYP_PNETO { get; set; }
        public decimal? U_SYP_PBRUTO { get; set; }

        public string U_SYP_PADUANAS { get; set; }
        public string U_SYP_PNAVIERA { get; set; }
        public string U_SYP_NROSOLDRAW { get; set; }

        public string U_SUN_SAFETY_KIT { get; set; }
        public string U_SYP_PSUNSHINE { get; set; }
        public string U_SYP_NRORECHAZO { get; set; }
        public string NumAtCard { get; set; }
        public string StrDescription { get; set; }
        public string StrName { get; set; }
        public string StrNameStrSignature { get; set; }
        public DateTime? StrDate { get; set; }
        public int? NtpID { get; set; }
        public int? StrAdditives { get; set; }

        // Auditoría
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}

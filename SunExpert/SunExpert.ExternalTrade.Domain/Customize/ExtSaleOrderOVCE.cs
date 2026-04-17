using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtSaleOrderOVCE
    {
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? DocDueDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public string Comments { get; set; }
        public string NumAtCard { get; set; }
        public decimal DocTotal { get; set; }
        public string DocStatus { get; set; }
        public string Canceled { get; set; }
        public int? SlpCode { get; set; }
        public string DocCur {  get; set; }
        public decimal? DocRate { get; set; }
        public string CntctName { get; set; }
        public string DocTypeName { get; set; }
        public string SummryTypeName { get; set; }
        public string SlpName { get; set; }
        public string OwnerFullName { get; set; }
        public decimal DocTotalFC { get; set; }
        public decimal TotalExpFC { get; set; }
        public decimal DocTotalAC { get; set; }

        public string U_SYP_MDMT { get; set; }
        public string U_SYP_NGUIA { get; set; }
        public DateTime? U_SYP_MDFE { get; set; }
        public string U_SYP_PNAVIERA { get; set; }

        public short? U_SYP_FILTROS { get; set; }           // smallint
        public string U_SYP_OL { get; set; }
        public DateTime? U_SYP_ETA { get; set; }
        public string U_SYP_CAMPANA { get; set; }
        public string U_SYP_CONTENEDOR { get; set; }
        public string U_SYP_AREAPROD { get; set; }
        public string U_SYP_DETQTYCAJA { get; set; }

        public short? U_SYP_EMBARQUE { get; set; }          // smallint

        public string U_SYP_BOOKING { get; set; }
        public string U_SYP_NAVIERA { get; set; }
        public string U_SYP_NAVE { get; set; }
        public string U_SYP_TEMPBL { get; set; }
        public string U_SYP_VIAJE { get; set; }
        public string U_SYP_COMENTARIOS { get; set; }
        public string U_SYP_CLIENTE { get; set; }
        public string U_SYP_DUA { get; set; }
        public string U_SYP_COD_CERT { get; set; }
        public string U_SYP_PTOEMBARQUE { get; set; }
        public string U_SYP_PTODESTINO { get; set; }
        public string U_SYP_NROSOLDRAW { get; set; }
        public string U_SYP_NRORECHAZO { get; set; }
        public string U_SYP_PADUANAS { get; set; }
        public string U_SYP_PSUNSHINE { get; set; }
        public string U_SYP_PSENASA { get; set; }
        public string U_SYP_PAPHIS { get; set; }

        public decimal? U_SYP_PNETO { get; set; }            // numeric(19,6)
        public decimal? U_SYP_PBRUTO { get; set; }           // numeric(19,6)

        public string U_SUN_PALLET1 { get; set; }
        public string U_SUN_PALLET2 { get; set; }
        public string U_SUN_TERMO1 { get; set; }
        public string U_SUN_TERMO2 { get; set; }

        public DateTime? U_SYP_FGUIA { get; set; }

        public decimal? U_SYP_TCAJAS { get; set; }           // numeric(19,6)

        public short? U_SUN_TIEMPOTRANSITO { get; set; }     // smallint

        public string U_SYP_NPEDIDO { get; set; }

        public string U_SUN_HUMIDITY { get; set; }
        public string U_SUN_VENTILATION { get; set; }
        public string U_SUN_ATMOSPHERE { get; set; }
        public string U_SUN_OXYGEN { get; set; }
        public string U_SUN_DIOXIDE { get; set; }
        public string U_SUN_BRAND { get; set; }
        public string U_SUN_PLAPROCESADORA { get; set; }

        public string U_SYP_MDRT { get; set; }
        public string U_SYP_MDNT { get; set; }
        public string U_SYP_MDFN { get; set; }
        public string U_SYP_MDFC { get; set; }
        public string U_SYP_MDVN { get; set; }
        public string U_SYP_MDVC { get; set; }
        public string U_SYP_MDVT { get; set; }

        public string U_SYP_ALMOL { get; set; }
        public string U_SYP_DIROL { get; set; }
        public string U_SYP_RUCOL { get; set; }
        public string U_SYP_Constancia { get; set; }
        public string U_SUN_DIRDESPACHO { get; set; }
        public string U_SUN_NAME_DRIVER { get; set; }
        public string U_SUN_LASTNAME_DRIVER { get; set; }
        public string U_SUN_PTOP_U { get; set; }
        public string U_SUN_PTOLL_U { get; set; }
        public string U_SUN_CODEST { get; set; }
        public string U_SUN_POTHERS { get; set; }
        public string U_SUN_SAFETY_KIT { get; set; }

        public virtual List<ExtSaleOrderDetailOVCE> ExtSaleOrderDetails { get; set; }
    }
}

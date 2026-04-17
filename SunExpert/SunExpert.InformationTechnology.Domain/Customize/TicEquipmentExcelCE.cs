using System.ComponentModel;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentExcelCE
    {
        [DisplayName("ID")]
        public int CgeID { get; set; }

        [DisplayName("TIPO EQUIPO")]
        public string CgeTypeEquipmentName { get; set; }

        [DisplayName("TIPO ASIGNACIÓN")]
        public string CgeTypeAssignsName { get; set; }

        [DisplayName("TIPO TENENCIA")]
        public string CgeTypeTenureText { get; set; }

        [DisplayName("MARCA")]
        public string CgeBrandName { get; set; }

        [DisplayName("MODELO")]
        public string CgeModelName { get; set; }

        [DisplayName("SERIE")]
        public string CgeSerie { get; set; }

        //public byte CgeAssigns { get; set; }
        [DisplayName("HOSTNAME")]
        public string CgeHostname { get; set; }

        [DisplayName("ANYDESK")]
        public string CgeAnydesk { get; set; }

        [DisplayName("ESTADO EQUIPO")]
        public string CgeStatusName { get; set; }

        [DisplayName("PERSONA ASIGNADA")]
        public string NtpFullName { get; set; }

        //[DisplayName("PERSONA ANTERIOR ASIGNADA")]
        //public string NtpFullNameLast { get; set; }

        [DisplayName("AREA")]
        public string AreName { get; set; }

    }
}

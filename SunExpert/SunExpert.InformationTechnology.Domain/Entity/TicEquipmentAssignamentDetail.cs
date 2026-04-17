namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentAssignamentDetail
    {
        public int AsdID { get; set; }
        public int AsgID { get; set; }
        public int CptID { get; set; }
        public int LcsID { get; set; }
        public byte? AsdStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual TicEquipmentAssignament TicEquipmentAssignament { get; set; }
    }
}

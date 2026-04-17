namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicPhysicalItem
    {
        public int PheID { get; set; }
        public byte? TypeEquipment { get; set; }
        public byte? TypeBrand { get; set; }
        public string PheModel { get; set; }
        public string PheSerie { get; set; }
        public byte? TypeColor { get; set; }
        public byte PheStatus { get; set; }
        public string PheObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        //public virtual List<TicPhysicalItemDetail> TicPhysicalItemDetails { get; set; }
    }
}

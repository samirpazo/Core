namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicPhysicalItemCE
    {
        public int PheID { get; set; }
        public byte? TypeEquipment { get; set; }
        public string TypeEquipmentName { get; set; }
        public byte? TypeBrand { get; set; }
        public string TypeBrandName { get; set; }
        public string PheModel { get; set; }
        public string PheSerie { get; set; }
        public byte? TypeColor { get; set; }
        public string TypeColorName { get; set; }
        public byte PheStatus { get; set; }
        public string PheStatusName { get; set; }
        public string PheObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


        //public virtual List<TicPhysicalItemDetailCE> TicPhysicalItemDetailCEs { get; set;  }

    }
}

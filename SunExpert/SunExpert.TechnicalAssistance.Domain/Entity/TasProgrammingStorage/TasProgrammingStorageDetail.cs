namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageDetail
    {

        public int PsdID { get; set; }
        public int FltID { get; set; }
        public int TypeLocation { get; set; }
        //public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public int VrtID { get; set; }
        public int PsdQuantity { get; set; }
        public int PsdQuantityReal { get; set; }

        //public int cLine { get; set; }

        public int PseID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual TasProgrammingStorage TasProgrammingStorage { get; set; }



        //public int cPsDetailID { get; set; }
        //public int cLocationID { get; set; }
        //public int cCultiveID { get; set; }
        //public int cTypeCultiveID { get; set; }
        //public int cVariety { get; set; }
        //public int cQuantity { get; set; }

        ////public int cLine { get; set; }

        //public int cProgrammingStorageID { get; set; }
        //public byte SecStatus { get; set; }

        //public virtual TasProgrammingStorage TasProgrammingStorage { get; set; }
    }
}

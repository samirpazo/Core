namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPalletPrePackingDetail
    {
        public int PppID { get; set; }
        public int PckID { get; set; }
        public int PltID { get; set; }
        public int OrdID { get; set; }
        public string UwoCustomerID { get; set; }
        public int PppNumberShipment { get; set; }
        public int PppPositionNumber { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //nuevo campo
        public int PppPrePackingNumber { get; set; }
        //fin de nuevos campos
        public byte IsAggrement { get; set; }


        public virtual PrfPalletPrePacking PrfPalletPrePacking { get; set; }


        //public int PlsID { get; set; } //PK
        //public int PltID { get; set; } //FK
        //public string PlsNumberContainer { get; set; } //Numero contenedor
        //public string PlsSealSunshine { get; set; } //Precinto sunshine
        //public string PlsSealSenasa { get; set; } //Precinto Senasa
        //public byte SecStatus { get; set; } 
        //public int UsrCreateID { get; set; }
        //public int UsrUpdateID { get; set; }
    }
}

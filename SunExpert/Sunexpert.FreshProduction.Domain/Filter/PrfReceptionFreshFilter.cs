using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshFilter
    {
        public int HvsID { get; set; }
        public int? cTypeServiceID { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        //public int cState { get; set; }
        //public int? cDestiny { get; set; }
        //public string cFundoMaquiladorID { get; set; }
        public string cLocationID { get; set; }
        public byte? filterAll { get; set; }
        public byte? filterClose { get; set; }
        public int? PrfID { get; set; }



        //Filtros Fresh
        public int? WpbID { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public int? TcrID { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? TypeState { get; set; }
        public bool? ViewZonLocation { get; set; }
        public int? TrnID { get; set; }
        public int? TypePrice { get; set; }
        public byte? TypeZonLocation { get; set; }

        //naves
        public byte? TypeShip { get; set; }
        public byte? IsDiscart { get; set; }
        public byte? RcfStatusSap { get; set; }
        public int? CmaID { get; set; }
        public int? RcfID { get; set; }
        public int? status { get; set; }
        public int? UserID { get; set; }
        public byte? TypeNegociation { get; set; }
        public byte? TypeBaler { get; set; }
    }
}

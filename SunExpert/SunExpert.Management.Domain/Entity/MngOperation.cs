using System;

namespace SunExpert.Management.Domain.Entity
{
    public class MngOperation
    {
        public int OptID { get; set; }
        public string OptFile { get; set; }
        public int DocNum { get; set; }
        public string OptParameter { get; set; }
        public string OptMessage { get; set; }
        public byte? TypeOperation { get; set; }
        public int IsOperation { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        //public virtual List<MngDetraction> ListDetraction { get; set; }

    }
}

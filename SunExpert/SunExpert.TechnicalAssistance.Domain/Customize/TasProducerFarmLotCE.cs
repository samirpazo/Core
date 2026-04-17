using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProducerFarmLotCE
    {
        public int PrdID { get; set; }
        public int PrsID { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
        public byte? TypeProducer { get; set; }
        public byte? TypeSupplier { get; set; }

        // ✅ Lista de lotes asociados a este productor
        public List<FarmLots> FarmLots { get; set; } = new List<FarmLots>();


    }
    public class FarmLots
    {
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public int? FagID { get; set; }
        public string FagCode { get; set; }
        public string FagName { get; set; }
        public string ZonIDText { get; set; }
        public string SzoIDText { get; set; }
        public string FagAddress { get; set; }
        public string TypeCropText { get; set; }
        public string TypeCultiveText { get; set; }
        public string VrtIDText { get; set; }
        public decimal? FltHectares { get; set; }
        public int? FltPlants { get; set; }
        public decimal? FltVolume { get; set; }

    }

}

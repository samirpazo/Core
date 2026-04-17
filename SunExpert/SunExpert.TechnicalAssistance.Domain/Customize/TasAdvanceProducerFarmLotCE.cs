using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerFarmLotCE
    {
        public int ApfID { get; set; }
        public int AdpID { get; set; }
        public string PrdCardName { get; set; }
        public int PrdID { get; set; }
        public int FltID { get; set; }
        public string FltName { get; set; }
        public int FagID { get; set; }
        public string FagCode { get; set; }
        public string FagName { get; set; }
        public int PrdCardCodeRc { get; set; } 
        public string PrdCardCodeRcFullName { get; set; } 

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string ZonIDText { get; set; } 
        public string SzoIDText { get; set; } 
        public string FagAddress { get; set; } 
        public string TypeCropText { get; set; } 
        public string TypeCultiveText { get; set; } 
        public string VrtIDText { get; set; } 
        public decimal? FltHectares { get; set; } 
        public int? FltPlants { get; set; }     
        public decimal? FltVolume { get; set; } 
        public decimal? FltJabasPotential { get; set; } 
        public string typeStatePhenologicalName { get; set; } 
        public decimal? StpPercentage { get; set; } 
        public string DateBeginHarvest { get; set; } 
        public string DateEndHarvest { get; set; } 
        public int? WptProjectedJabas { get; set; } 
        public string PrdCardCode { get; set; }
        public virtual TasAdvanceProducerCE AdvanceProducer { get; set; }
    }
}

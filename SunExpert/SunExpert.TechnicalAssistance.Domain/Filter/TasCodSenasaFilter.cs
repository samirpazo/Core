using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasCodSenasaFilter
    {
        public string CodSenasa { get; set; }
        public int FagID { get; set; }
        public DateTime Date { get; set; }
        public byte ValidateAlert { get; set; }
        public List<int> FltIDs { get; set; } //Leyner
    }
}

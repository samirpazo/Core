using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Filter
{
    public class ExtSaleOrderFilter
    {
        public DateTime? DocDateBegin {  get; set; }
        public DateTime? DocDateEnd {  get; set; }
        public int? DocEntry { get; set; } //Leyner
        public int? DocNum { get; set; } //Leyner
        public string Sumary { get; set; } //Leyner
        public int? CmpID { get; set; }
        public byte? TypeCultive { get; set; }
        public string CustomerID { get; set; }
        public byte? ShowContainers { get; set; }
        public int? WeekNumber { get; set; }
        public byte? ViewScheduled { get; set; }
        public DateTime? ScheduledDate { get; set; }
    }
}

using System;

namespace Sunexpert.FreshProduction.Domain.Filter
{
    public class PrfCountingBoxesPresentationFilter
    {
        public string CbpNumberDocument { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? TypeLine { get; set; }
        public byte? TypeBelt { get; set; }
        public DateTime? CbpBeginDate { get; set; }
        public byte? TypeTurn {  get; set; }
    }
}

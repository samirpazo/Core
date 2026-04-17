using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReportCalibratePDF
    {
        public int Flag { get; set; }
        public string NameReport { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public string NameProc { get; set; }
        public int VrtID { get; set; }
        public byte? TypeCrop { get; set; }
    }
}

using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MenuTypeCE
    {
        public int MntID { get; set; }
        public string MntName { get; set; }
        public string MntAbbreviature { get; set; }
        public string MntDescription { get; set; }
        public DateTime MntValidityDate { get; set; }
        public byte MntStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public byte? MntIsPrincipal { get; set; }
    }
}

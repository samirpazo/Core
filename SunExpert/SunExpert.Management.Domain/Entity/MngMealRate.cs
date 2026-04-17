namespace SunExpert.Management.Domain
{
    public partial class MngMealRate
    {
        public int MlrID { get; set; }
        public System.DateTime MlrValidityDate { get; set; }
        public int MltID { get; set; }
        public int MntID { get; set; }
        public decimal MlrPrice { get; set; }
        public decimal MlrDiscount { get; set; }
        public int SecStatus { get; set; }

        public virtual MngMealType MngMealType { get; set; }
        public virtual MngMenuType MngMenuType { get; set; }
    }
}

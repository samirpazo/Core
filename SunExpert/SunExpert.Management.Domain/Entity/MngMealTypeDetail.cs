namespace SunExpert.Management.Domain
{
    public partial class MngMealTypeDetail
    {
        public int MtdID { get; set; }
        public int MltID { get; set; }
        public byte TypeContent { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }

        public virtual MngMealType MngMealType { get; set; }
    }
}

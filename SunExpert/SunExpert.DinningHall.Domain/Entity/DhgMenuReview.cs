namespace SunExpert.DinningHall.Domain.Entity
{
    public class DhgMenuReview
    {
        public int MrwID { get; set; }
        public int MndID { get; set; }
        public int MrwRating { get; set; }
        public string MrwComment { get; set; }
        public int UsrID { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
    }
}

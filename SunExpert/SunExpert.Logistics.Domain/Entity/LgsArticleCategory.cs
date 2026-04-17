using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsArticleCategory
    {
        public LgsArticleCategory(int ArcID, string ArcDescription, byte ArcStatus, byte SecStatus, DateTime SecCreate,
           DateTime SecUpdate, int UsrCreateID, int UsrUpdateID)
        {
            this.ArcID = ArcID;
            this.ArcDescription = ArcDescription;
            this.ArcStatus = ArcStatus;
            this.SecStatus = SecStatus;
            this.SecCreate = SecCreate;
            this.SecUpdate = SecUpdate;
            this.UsrCreateID = UsrCreateID;
            this.UsrUpdateID = UsrUpdateID;
        }
        public static LgsArticleCategory Create(string ArtDescription, int UsrCreateID)
        {
            return new LgsArticleCategory(0, ArtDescription, 1, 1, DateTime.Now, DateTime.Now, UsrCreateID, 0);
        }
        public int ArcID { get; set; }
        public string ArcDescription { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public byte ArcStatus { get; set; }
        public byte SecStatus { get; set; }
    }
}

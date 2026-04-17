using System;

namespace SunExpert.Management.Domain
{
    public partial class MngMealConsumption
    {
        public int McsID { get; set; }
        public int MndID { get; set; }
        public byte TypeReservation { get; set; }
        public System.DateTime McsReservationDate { get; set; }
        public System.DateTime McsDate { get; set; }
        public Nullable<int> NtpID { get; set; }
        public int CceID { get; set; }
        public Nullable<int> CtmID { get; set; }
        public string McsTicketNumber { get; set; }
        public Nullable<byte> TypePersonDocument { get; set; }
        public string McsPersonDocumentNumber { get; set; }
        public string McsPersonPaternalSurname { get; set; }
        public string McsPersonMaternalSurname { get; set; }
        public string McsPersonName { get; set; }
        public Nullable<System.DateTime> McsConsumptionDate { get; set; }
        public Nullable<System.DateTime> McsCancelDate { get; set; }
        public Nullable<decimal> McsPrice { get; set; }
        public Nullable<decimal> McsDiscount { get; set; }
        public Nullable<byte> McsIsVisit { get; set; }
        public byte McsStatus { get; set; }
        public string McsObservation { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public virtual MngMenuDaily MngMenuDaily { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}

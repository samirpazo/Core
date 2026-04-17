using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class DghBalanceDinningRoomCE
    {
        public int McsID { get; set; }
        public int? MndID { get; set; }
        public byte? TypeReservation { get; set; }
        public DateTime? McsReservationDate { get; set; }
        public int? NtpID { get; set; }
        public int? CceID { get; set; }
        public int? CtmID { get; set; }
        public string McsTicketNumber { get; set; }
        public byte TypePersonDocumentNumber { get; set; }
        public string McsPersonDocumentNumber { get; set; }
        public string McsPersonPaternalSurname { get; set; }
        public string McsPersonMaternalSurname { get; set; }
        public string McsPersonName { get; set; }
        public DateTime? McsConsumptionDate { get; set; }
        public DateTime? McsCancelDate { get; set; }
        public decimal McsPrice { get; set; }
        public decimal McsDiscount { get; set; }
        public byte? McsIsVisit { get; set; }
        public byte McsStatus { get; set; }
        public string McsObservation { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeCost { get; set; }
        public int? MntID { get; set; }
        public int? MltID { get; set; }
        public byte? TypeAccessReserve { get; set; }
        public int? BslID { get; set; }
        public byte? TypeConsumption { get; set; }


        public string NtpFullName { get; set; }
        public int? TypeMeal { get; set; }
        public string TypeMealName { get; set; }
    }
}

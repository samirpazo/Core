using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MealConsumptionCE
    {
        public string TypeReservationText { get; set; }
        public string TypeConsumptionText { get; set; }
        public string OptionReserveText { get; set; }
        public byte? TypeMeal { get; set; }
        public string MealTypeText { get; set; }
        public string MenuTypeText { get; set; }
        public string TypeCostText { get; set; }
        public int? McsID { get; set; }
        public int? LqdID { get; set; }
        public byte? All { get; set; }
        public int? MndID { get; set; }
        public byte? TypeReservation { get; set; }
        public DateTime? McsReservationDate { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? NtpID { get; set; }
        public int? CceID { get; set; }
        public int? CtmID { get; set; }
        public string McsTicketNumber { get; set; }
        public byte? TypePersonDocumentNumber { get; set; }
        public string McsPersonDocumentNumber { get; set; }
        public string McsPersonPaternalSurname { get; set; }
        public string McsPersonMaternalSurname { get; set; }
        public string McsPersonName { get; set; }
        public DateTime? McsConsumptionDate { get; set; }
        public DateTime? McsCancelDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public decimal? McsPrice { get; set; }
        public decimal? McsPriceLocal { get; set; }
        public decimal? McsDiscount { get; set; }
        public byte? McsIsVisit { get; set; }
        public byte? McsStatus { get; set; }
        public string McsObservation { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeAccessReserve { get; set; }
        public int? AreID { get; set; }
        public int? MntID { get; set; }
        public int? MltID { get; set; }
        public string AreaText { get; set; }
        public int? McsQuantity { get; set; }
        public int? QuantityBreakfast { get; set; }
        public int? QuantityLunch { get; set; }
        public int? QuantityDinner { get; set; }
        public int? QuantityBreak { get; set; }
        public int? Visits { get; set; }
        public int? NotConsumed { get; set; }
        public int? Consumed { get; set; }
        public int? UnplannedConsumed { get; set; }
        public int? Unplanned { get; set; }
        public int? Reservations { get; set; }
        public int? ReservesConsumed { get; set; }
        public int? ExtrasConsumed { get; set; }
        public decimal? PaymentLocal { get; set; }
        public decimal? PaymentNoIGV { get; set; }
        public decimal? DiscountTotal { get; set; }
        public decimal? Total { get; set; }
        public string Period { get; set; }
        public string CenterCostText { get; set; }
        public string BusinessLineText { get; set; }
        public string TypeMealText { get; set; }
        public string ContentText { get; set; }
        public string TypeWorkerText { get; set; }
        public byte? TypeWorker { get; set; }
        public byte? TypeCost { get; set; }
        public int? BslID { get; set; }
        public byte? TypeConsumption { get; set; }
        public int? SAPOrderID { get; set; }
        public byte? StatusLiquidation { get; set; }
        public List<MealConsumptionCE> listForMeals { get; set; }
        public virtual List<MealConsumptionCE> listForCostCenter { get; set; }
        public LiquidationCE liquidation { get; set; }
        public int? CtrID { get; set; }
    }
}

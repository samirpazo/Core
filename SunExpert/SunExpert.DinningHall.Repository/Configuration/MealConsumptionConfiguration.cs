using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    class MealConsumptionConfiguration : EntityTypeConfiguration<MealConsumption>
    {
        public MealConsumptionConfiguration() : this("dbo") { }
        public MealConsumptionConfiguration(string schema)
        {
            ToTable("DghMealConsumption", schema);
            HasKey(x => x.McsID);
            Property(x => x.McsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMealConsumption_I")
                .Parameter(p => p.MndID, "MndID")
                .Parameter(p => p.TypeReservation, "TypeReservation")
                .Parameter(p => p.McsReservationDate, "McsReservationDate")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.McsTicketNumber, "McsTicketNumber")
                .Parameter(p => p.TypePersonDocumentNumber, "TypePersonDocumentNumber")
                .Parameter(p => p.McsPersonDocumentNumber, "McsPersonDocumentNumber")
                .Parameter(p => p.McsPersonPaternalSurname, "McsPersonPaternalSurname")
                .Parameter(p => p.McsPersonMaternalSurname, "McsPersonMaternalSurname")
                .Parameter(p => p.McsPersonName, "McsPersonName")
                 .Parameter(p => p.McsConsumptionDate, "McsConsumptionDate")
                 .Parameter(p => p.McsCancelDate, "McsCancelDate")
                 .Parameter(p => p.McsPrice, "McsPrice")
                  .Parameter(p => p.McsDiscount, "McsDiscount")
                   .Parameter(p => p.McsIsVisit, "McsIsVisit")
                   .Parameter(p => p.McsStatus, "McsStatus")
                  .Parameter(p => p.McsObservation, "McsObservation")
               .Parameter(p => p.MltID, "MltID")
               .Parameter(p => p.MntID, "MntID")
                 .Parameter(p => p.TypeAccessReserve, "TypeAccessReserve")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.TypeConsumption, "TypeConsumption")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

            )
            .Update(u =>
                u.HasName("dbo.DghMealConsumption_U")
                .Parameter(p => p.McsID, "McsID")
                  .Parameter(p => p.MndID, "MndID")
                .Parameter(p => p.TypeReservation, "TypeReservation")
                .Parameter(p => p.McsReservationDate, "McsReservationDate")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.McsTicketNumber, "McsTicketNumber")
                .Parameter(p => p.TypePersonDocumentNumber, "TypePersonDocumentNumber")
                  .Parameter(p => p.McsPersonDocumentNumber, "McsPersonDocumentNumber")
                    .Parameter(p => p.McsPersonPaternalSurname, "McsPersonPaternalSurname")
                      .Parameter(p => p.McsPersonMaternalSurname, "McsPersonMaternalSurname")
                        .Parameter(p => p.McsPersonName, "McsPersonName")
                          .Parameter(p => p.McsConsumptionDate, "McsConsumptionDate")
                            .Parameter(p => p.McsCancelDate, "McsCancelDate")
                              .Parameter(p => p.McsPrice, "McsPrice")
                                .Parameter(p => p.McsDiscount, "McsDiscount")
                                  .Parameter(p => p.McsIsVisit, "McsIsVisit")
                                    .Parameter(p => p.McsStatus, "McsStatus")
                                    .Parameter(p => p.McsObservation, "McsObservation")

                                     .Parameter(p => p.MltID, "MltID")
                                    .Parameter(p => p.MntID, "MntID")
                                       .Parameter(p => p.TypeAccessReserve, "TypeAccessReserve")
                                              .Parameter(p => p.TypeCost, "TypeCost")

                                      .Parameter(p => p.BslID, "BslID")
    .Parameter(p => p.TypeConsumption, "TypeConsumption")

                                    .Parameter(p => p.SecStatus, "SecStatus")

                                      .Parameter(p => p.UsrCreateID, "UsrCreateID")
                                       .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

            )
        );
        }
    }
}
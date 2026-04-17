using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    internal sealed class MealTypeConfiguration : EntityTypeConfiguration<MealType>
    {
        public MealTypeConfiguration() : this("dbo") { }
        public MealTypeConfiguration(string schema)
        {
            ToTable("DghMealtype", schema);
            HasKey(x => x.MltID);
            Property(x => x.MltID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMealType_I")
                .Parameter(p => p.TypeMeal, "TypeMeal")
                .Parameter(p => p.MltPriceDefault, "MltPriceDefault")
                .Parameter(p => p.MltDiscountDefault, "MltDiscountDefault")
                .Parameter(p => p.MltBeginHour, "MltBeginHour")
                .Parameter(p => p.MltEndHour, "MltEndHour")
                 .Parameter(p => p.MltBeforeHoursCancel, "MltBeforeHoursCancel")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.DghMealType_U")
                .Parameter(p => p.MltID, "MltID")
                 .Parameter(p => p.TypeMeal, "TypeMeal")
                .Parameter(p => p.MltPriceDefault, "MltPriceDefault")
                .Parameter(p => p.MltDiscountDefault, "MltDiscountDefault")
                .Parameter(p => p.MltBeginHour, "MltBeginHour")
                .Parameter(p => p.MltEndHour, "MltEndHour")
                      .Parameter(p => p.MltBeforeHoursCancel, "MltBeforeHoursCancel")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
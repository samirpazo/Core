using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    public class MealRateConfiguration : EntityTypeConfiguration<MealRate>
    {
        public MealRateConfiguration() : this("dbo") { }
        public MealRateConfiguration(string schema)
        {
            ToTable("DghMealRate", schema);
            HasKey(x => x.MlrID);
            Property(x => x.MlrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMealRate_I")
                .Parameter(p => p.MlrValidityDate, "MlrValidityDate")
                .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MlrPrice, "MlrPrice")
                .Parameter(p => p.MrlDiscount, "MrlDiscount")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.DghMealRate_U")
                .Parameter(p => p.MlrID, "MlrID")
                .Parameter(p => p.MlrValidityDate, "MlrValidityDate")
                .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.MntID, "MntID")
                .Parameter(p => p.MlrPrice, "MlrPrice")
                .Parameter(p => p.MrlDiscount, "MrlDiscount")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}

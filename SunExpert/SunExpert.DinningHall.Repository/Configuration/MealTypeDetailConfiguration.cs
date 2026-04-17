using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    public class MealTypeDetailConfiguration : EntityTypeConfiguration<MealTypeDetail>
    {
        public MealTypeDetailConfiguration() : this("dbo") { }
        public MealTypeDetailConfiguration(string schema)
        {
            ToTable("DghMealTypeDetail", schema);
            HasKey(x => x.MtdID);
            Property(x => x.MtdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghMealTypeDetail_I")
                .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.TypeContent, "TypeContent")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.DghMealTypeDetail_U")
                .Parameter(p => p.MtdID, "MtdID")
                  .Parameter(p => p.MltID, "MltID")
                .Parameter(p => p.TypeContent, "TypeContent")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
